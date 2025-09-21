using Assets.Scripts.GridSystem;
using Assets.Scripts;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using BepInEx.Configuration;
using Assets.Scripts.Objects.Pipes;
using Assets.Scripts.Objects;
using Assets.Scripts.Localization2;
using Assets.Scripts.Objects.Electrical;
using SimpleSpritePacker;
using Assets.Scripts.UI;
using Assets.Scripts.Inventory;

namespace SmarterStow;

[BepInPlugin("Nikku.SmarterStow", "SmarterStow", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
    private static Harmony harmony;

    private void Awake()
    {
        harmony = new Harmony("Nikku.SmarterStow");
        harmony.PatchAll();
    }
}

[HarmonyPatch(typeof(InventoryManager), nameof(InventoryManager.SmartStow))]
class SmartStowPatch
{
    static bool Prefix(Slot selectedSlot)
    {
        //Debug.Log("\nSmartStowFix()");

        if (selectedSlot == null || selectedSlot.Occupant == null)
        {
            return true;
        }

        foreach (Slot slot in InventoryManager.ParentHuman.Slots)
        {
            if (slot == null)
            {
                continue;
            }

            if (slot.Occupant == null)
            {
                continue;
            }
            
            // Loop through each potential container (only 1 layer deep)
            foreach (Slot slot2 in slot.Occupant.Slots)
            {
                if (slot2.Occupant == null)
                {
                    continue;
                }
                
                if(slot2.Occupant.GetPrefabName() == selectedSlot.Occupant.GetPrefabName() && slot2 != selectedSlot)
                {
                    if(Slot.CanMerge(selectedSlot.Occupant, slot2))
                    {
                        slot2.PlayerMergeToSlot(selectedSlot.Get<IMergeable>());
                        InventoryWindowManager.Instance.TryUpdateSelectedInventorySlot(slot2);
                        return false;
                    }
                }
            }
        }

        return true;
    }
}