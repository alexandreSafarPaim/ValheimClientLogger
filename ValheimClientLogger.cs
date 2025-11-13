using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using ValheimClientLogger.Utils;

namespace ValheimClientLogger
{
    /// <summary>
    /// Plugin cliente do Valheim Logger
    /// Detecta eventos localmente e envia para o servidor via RPC
    /// </summary>
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class ValheimClientLogger : BaseUnityPlugin
    {
        public const string PluginGUID = "com.paim.valheimlogger.client";
        public const string PluginName = "Valheim Client Logger";
        public const string PluginVersion = "1.0.0";

        // IMPORTANTE: Deve ser o mesmo GUID do servidor para RPC funcionar
        public const string ServerPluginGUID = "com.paim.valheimlogger";

        private readonly Harmony _harmony = new Harmony(PluginGUID);

        // Logger estático para acesso nos patches
        public static ManualLogSource StaticLogger { get; private set; }

        // Configurações
        public static ConfigEntry<bool> EnableDebugLogs;
        public static ConfigEntry<string> ServerName;

        /// <summary>
        /// Método chamado quando o plugin é carregado pelo BepInEx
        /// </summary>
        private void Awake()
        {
            StaticLogger = Logger;

            // Carrega configurações
            LoadConfiguration();

            Logger.LogInfo($"{PluginName} v{PluginVersion} is loading...");

            // Aplica todos os patches usando Harmony
            try
            {
                _harmony.PatchAll();
                Logger.LogInfo("All Harmony patches applied successfully");

                // Listar patches aplicados
                var patchedMethods = _harmony.GetPatchedMethods();
                Logger.LogInfo("=== PATCHED METHODS ===");
                foreach (var method in patchedMethods)
                {
                    Logger.LogInfo($"  Patched: {method.DeclaringType?.Name}.{method.Name}");
                }
                Logger.LogInfo("=== END PATCHED METHODS ===");
            }
            catch (Exception ex)
            {
                Logger.LogError($"Failed to apply Harmony patches: {ex.Message}\n{ex.StackTrace}");
            }

            Logger.LogInfo($"{PluginName} v{PluginVersion} loaded successfully!");
        }

        /// <summary>
        /// Carrega as configurações do plugin
        /// </summary>
        private void LoadConfiguration()
        {
            ServerName = Config.Bind(
                "Server",
                "Name",
                "Tios Doteiros",
                "Nome do servidor que aparecerá nos eventos enviados"
            );

            EnableDebugLogs = Config.Bind(
                "Debug",
                "EnableDebugLogs",
                true,
                "Habilita logs de debug detalhados (útil para troubleshooting)"
            );

            Logger.LogInfo("Configuration loaded:");
            Logger.LogInfo($"  Server Name: {ServerName.Value}");
            Logger.LogInfo($"  Debug Logs: {EnableDebugLogs.Value}");
        }

        /// <summary>
        /// Envia um evento para o servidor via RPC
        /// </summary>
        public static void SendEventToServer(string eventType, Dictionary<string, object> eventData)
        {
            try
            {
                if (ZRoutedRpc.instance == null)
                {
                    StaticLogger?.LogWarning("ZRoutedRpc not ready, cannot send event");
                    return;
                }

                if (ZNet.instance == null)
                {
                    StaticLogger?.LogWarning("ZNet not ready, skipping event send");
                    return;
                }

                // Verifica se não é servidor dedicado
                if (ZNet.instance.IsServer() && !ZNet.instance.IsDedicated())
                {
                    StaticLogger?.LogDebug("Running as local host, skipping event send to avoid loop");
                    return;
                }

                // Serializa o evento para JSON
                string eventJson = JsonHelper.Serialize(eventData);

                if (EnableDebugLogs.Value)
                {
                    StaticLogger?.LogDebug($"[CLIENT] Sending event to server: {eventType}");
                    StaticLogger?.LogDebug($"[CLIENT] Event data: {eventJson}");
                }

                // Cria o pacote
                ZPackage package = new ZPackage();
                package.Write(eventType);
                package.Write(eventJson);

                // Envia para o servidor (usa ZRoutedRpc.Everybody que enviará para o servidor)
                ZRoutedRpc.instance.InvokeRoutedRPC(ZRoutedRpc.Everybody,
                    ServerPluginGUID + ".LogEvent", package);

                StaticLogger?.LogInfo($"[CLIENT] Event sent to server: {eventType}");
            }
            catch (Exception ex)
            {
                StaticLogger?.LogError($"Error sending event to server: {ex.Message}\n{ex.StackTrace}");
            }
        }

        /// <summary>
        /// Chamado quando o plugin é destruído
        /// </summary>
        private void OnDestroy()
        {
            Logger.LogInfo($"{PluginName} is shutting down...");
            _harmony?.UnpatchSelf();
            Logger.LogInfo($"{PluginName} shutdown complete");
        }
    }
}
