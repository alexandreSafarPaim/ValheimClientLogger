using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace ValheimClientLogger.Patches
{
    /// <summary>
    /// Patch para detectar coleta de itens no cliente
    /// </summary>
    [HarmonyPatch(typeof(Humanoid), nameof(Humanoid.Pickup))]
    public static class Patch_Humanoid_Pickup
    {
        [HarmonyPostfix]
        public static void Postfix(Humanoid __instance, GameObject go, bool __result)
        {
            // DESABILITADO - gera muitos eventos
            return;

            try
            {
                // Pickup falhou
                if (!__result)
                    return;

                // Verifica se é o jogador local
                if (!__instance.IsPlayer())
                    return;

                Player player = __instance as Player;
                if (player == null || player != Player.m_localPlayer)
                    return;

                // Pega informações do item
                ItemDrop itemDrop = go?.GetComponent<ItemDrop>();
                if (itemDrop == null || itemDrop.m_itemData == null)
                    return;

                // Pega o nome interno (remove $ e prefixos de localização)
                string itemInternalName = itemDrop.m_itemData.m_shared.m_name;
                if (itemInternalName.StartsWith("$"))
                {
                    // Remove $item_ prefix para deixar só o nome em inglês
                    itemInternalName = itemInternalName.Replace("$item_", "").Replace("$", "");
                }

                // Nome do prefab do GameObject
                string itemPrefabName = go.name.Replace("(Clone)", "").Trim();

                ValheimClientLogger.StaticLogger?.LogInfo(
                    $"[CLIENT] Item picked up: {itemInternalName} x{itemDrop.m_itemData.m_stack}"
                );

                // Constrói o evento
                var eventData = new Dictionary<string, object>
                {
                    ["timestamp"] = DateTime.UtcNow.ToString("o"),
                    ["serverName"] = ValheimClientLogger.ServerName.Value,
                    ["eventType"] = "item_pickup",
                    ["playerName"] = player.GetPlayerName(),
                    ["playerID"] = player.GetPlayerID().ToString(),
                    ["details"] = new Dictionary<string, object>
                    {
                        ["itemName"] = itemInternalName,
                        ["itemPrefabName"] = itemPrefabName,
                        ["itemType"] = itemDrop.m_itemData.m_shared.m_itemType.ToString(),
                        ["quantity"] = itemDrop.m_itemData.m_stack,
                        ["quality"] = itemDrop.m_itemData.m_quality,
                        ["position"] = new Dictionary<string, object>
                        {
                            ["x"] = go.transform.position.x,
                            ["y"] = go.transform.position.y,
                            ["z"] = go.transform.position.z
                        }
                    }
                };

                // Envia para o servidor
                ValheimClientLogger.SendEventToServer("item_pickup", eventData);
            }
            catch (Exception ex)
            {
                ValheimClientLogger.StaticLogger?.LogError(
                    $"Error in Patch_Humanoid_Pickup: {ex.Message}\n{ex.StackTrace}"
                );
            }
        }
    }
}
