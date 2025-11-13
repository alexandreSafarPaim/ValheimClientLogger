using System;
using System.Collections.Generic;
using HarmonyLib;

namespace ValheimClientLogger.Patches
{
    /// <summary>
    /// Patch para detectar morte de mobs no cliente
    /// </summary>
    [HarmonyPatch(typeof(Character), "OnDeath")]
    public static class Patch_Character_OnDeath
    {
        [HarmonyPostfix]
        public static void Postfix(Character __instance)
        {
            try
            {
                if (__instance == null)
                    return;

                // Ignora jogadores
                if (__instance.IsPlayer())
                    return;

                // Pega o jogador local
                Player localPlayer = Player.m_localPlayer;
                if (localPlayer == null)
                    return;

                // Tenta identificar o atacante através do último hit
                var lastHitField = typeof(Character).GetField("m_lastHit",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

                HitData lastHit = lastHitField?.GetValue(__instance) as HitData;
                if (lastHit == null)
                    return;

                // Verifica se o atacante é o jogador local
                Character attacker = lastHit.GetAttacker();
                if (attacker == null || !attacker.IsPlayer())
                    return;

                Player killer = attacker as Player;
                if (killer == null || killer != localPlayer)
                    return;

                // Pega o nome do prefab (nome interno em inglês)
                string mobName = __instance.gameObject.name.Replace("(Clone)", "").Trim();
                string mobDisplayName = __instance.GetHoverName();

                ValheimClientLogger.StaticLogger?.LogInfo(
                    $"[CLIENT] Mob killed: {mobName} ({mobDisplayName}) by {killer.GetPlayerName()}"
                );

                // Constrói o evento
                var eventData = new Dictionary<string, object>
                {
                    ["timestamp"] = DateTime.UtcNow.ToString("o"),
                    ["serverName"] = ValheimClientLogger.ServerName.Value,
                    ["eventType"] = "mob_kill",
                    ["playerName"] = killer.GetPlayerName(),
                    ["playerID"] = killer.GetPlayerID().ToString(),
                    ["details"] = new Dictionary<string, object>
                    {
                        ["mobName"] = mobName,
                        ["mobDisplayName"] = mobDisplayName,
                        ["mobLevel"] = __instance.GetLevel(),
                        ["mobMaxHealth"] = __instance.GetMaxHealth(),
                        ["position"] = new Dictionary<string, object>
                        {
                            ["x"] = __instance.transform.position.x,
                            ["y"] = __instance.transform.position.y,
                            ["z"] = __instance.transform.position.z
                        },
                        ["isBoss"] = __instance.IsBoss()
                    }
                };

                // Envia para o servidor
                ValheimClientLogger.SendEventToServer("mob_kill", eventData);
            }
            catch (Exception ex)
            {
                ValheimClientLogger.StaticLogger?.LogError(
                    $"Error in Patch_Character_OnDeath: {ex.Message}\n{ex.StackTrace}"
                );
            }
        }
    }
}
