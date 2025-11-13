using System;
using System.Collections.Generic;
using HarmonyLib;

namespace ValheimClientLogger.Patches
{
    /// <summary>
    /// Patch para detectar aumento de skill no cliente
    /// </summary>
    [HarmonyPatch(typeof(Skills), nameof(Skills.RaiseSkill))]
    public static class Patch_Skills_RaiseSkill
    {
        // Guarda o último nível inteiro que foi logado para cada skill
        private static Dictionary<Skills.SkillType, int> _lastLoggedLevel = new Dictionary<Skills.SkillType, int>();

        /// <summary>
        /// Reseta o tracking de níveis (chamado no logout)
        /// </summary>
        public static void ResetTracking()
        {
            _lastLoggedLevel.Clear();
        }

        [HarmonyPostfix]
        public static void Postfix(Skills __instance, Skills.SkillType skillType, float factor)
        {
            try
            {
                // Pega o jogador dono das skills usando reflection
                var playerField = typeof(Skills).GetField("m_player",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

                Player player = playerField?.GetValue(__instance) as Player;
                if (player == null || player != Player.m_localPlayer)
                    return;

                // Acessa diretamente a lista de skills
                var skillDataField = typeof(Skills).GetField("m_skillData",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

                var skillData = skillDataField?.GetValue(__instance) as Dictionary<Skills.SkillType, Skills.Skill>;
                if (skillData == null || !skillData.ContainsKey(skillType))
                    return;

                Skills.Skill skill = skillData[skillType];
                float skillLevel = skill.m_level;
                int currentLevelInt = (int)skillLevel;

                // Verifica se já logamos este nível
                if (_lastLoggedLevel.ContainsKey(skillType) && _lastLoggedLevel[skillType] >= currentLevelInt)
                    return;

                // Atualiza o último nível logado
                int previousLevel = _lastLoggedLevel.ContainsKey(skillType) ? _lastLoggedLevel[skillType] : currentLevelInt - 1;
                _lastLoggedLevel[skillType] = currentLevelInt;

                ValheimClientLogger.StaticLogger?.LogInfo(
                    $"[CLIENT] Skill level up: {skillType} reached level {currentLevelInt} (was {previousLevel})"
                );

                // Constrói o evento
                var eventData = new Dictionary<string, object>
                {
                    ["timestamp"] = DateTime.UtcNow.ToString("o"),
                    ["serverName"] = ValheimClientLogger.ServerName.Value,
                    ["eventType"] = "skill_level_up",
                    ["playerName"] = player.GetPlayerName(),
                    ["playerID"] = player.GetPlayerID().ToString(),
                    ["details"] = new Dictionary<string, object>
                    {
                        ["skillType"] = skillType.ToString(),
                        ["newLevel"] = currentLevelInt,
                        ["previousLevel"] = previousLevel
                    }
                };

                // Envia para o servidor
                ValheimClientLogger.SendEventToServer("skill_raise", eventData);
            }
            catch (Exception ex)
            {
                ValheimClientLogger.StaticLogger?.LogError(
                    $"Error in Patch_Skills_RaiseSkill: {ex.Message}\n{ex.StackTrace}"
                );
            }
        }
    }
}
