using System;
using System.Collections.Generic;
using HarmonyLib;

namespace ValheimClientLogger.Patches
{
    /// <summary>
    /// Patch para detectar login do jogador
    /// Usa OnSpawned que é chamado quando o player realmente entra no mundo
    /// </summary>
    [HarmonyPatch(typeof(Player), "OnSpawned")]
    public static class Patch_Player_Login
    {
        public static bool _hasLogged = false;

        [HarmonyPostfix]
        public static void Postfix(Player __instance)
        {
            try
            {
                // Só loga uma vez por sessão
                if (_hasLogged)
                    return;

                Player player = __instance;
                if (player == null || player != Player.m_localPlayer)
                    return;

                _hasLogged = true;

                ValheimClientLogger.StaticLogger?.LogInfo(
                    $"[CLIENT] Player logged in: {player.GetPlayerName()}"
                );

                // Constrói o evento
                var eventData = new Dictionary<string, object>
                {
                    ["timestamp"] = DateTime.UtcNow.ToString("o"),
                    ["serverName"] = ValheimClientLogger.ServerName.Value,
                    ["eventType"] = "player_login",
                    ["playerName"] = player.GetPlayerName(),
                    ["playerID"] = player.GetPlayerID().ToString(),
                    ["details"] = new Dictionary<string, object>
                    {
                        ["position"] = new Dictionary<string, object>
                        {
                            ["x"] = player.transform.position.x,
                            ["y"] = player.transform.position.y,
                            ["z"] = player.transform.position.z
                        }
                    }
                };

                // Envia para o servidor
                ValheimClientLogger.SendEventToServer("player_login", eventData);
            }
            catch (Exception ex)
            {
                ValheimClientLogger.StaticLogger?.LogError(
                    $"Error in Patch_Player_Login: {ex.Message}\n{ex.StackTrace}"
                );
            }
        }
    }
}
