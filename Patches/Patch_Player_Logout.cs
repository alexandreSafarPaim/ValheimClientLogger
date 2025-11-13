using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace ValheimClientLogger.Patches
{
    /// <summary>
    /// Patch para detectar logout/disconnect do jogador
    /// </summary>
    [HarmonyPatch(typeof(Game), "Logout")]
    public static class Patch_Player_Logout
    {
        [HarmonyPrefix]
        public static void Prefix()
        {
            try
            {
                Player player = Player.m_localPlayer;
                if (player == null)
                    return;

                ValheimClientLogger.StaticLogger?.LogInfo(
                    $"[CLIENT] Player logging out: {player.GetPlayerName()}"
                );

                // Constrói o evento
                var eventData = new Dictionary<string, object>
                {
                    ["timestamp"] = DateTime.UtcNow.ToString("o"),
                    ["serverName"] = ValheimClientLogger.ServerName.Value,
                    ["eventType"] = "player_logout",
                    ["playerName"] = player.GetPlayerName(),
                    ["playerID"] = player.GetPlayerID().ToString(),
                    ["details"] = new Dictionary<string, object>
                    {
                        ["position"] = new Dictionary<string, object>
                        {
                            ["x"] = player.transform.position.x,
                            ["y"] = player.transform.position.y,
                            ["z"] = player.transform.position.z
                        },
                        ["playTime"] = Time.time
                    }
                };

                // Envia para o servidor e aguarda um pouco para garantir que o RPC é enviado
                ValheimClientLogger.SendEventToServer("player_logout", eventData);

                // Reset login flag para permitir re-login
                Patch_Player_Login._hasLogged = false;

                // Reset skill tracking para permitir detecção correta no próximo login
                Patch_Skills_RaiseSkill.ResetTracking();

                // Aguarda um pouco para o RPC ser enviado antes do jogo fechar
                System.Threading.Thread.Sleep(500);
            }
            catch (Exception ex)
            {
                ValheimClientLogger.StaticLogger?.LogError(
                    $"Error in Patch_Player_Logout: {ex.Message}\n{ex.StackTrace}"
                );
            }
        }
    }
}
