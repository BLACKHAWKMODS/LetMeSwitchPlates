using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Linq;
using System.Reflection;

namespace LMSP.Patches
{
    internal class PlateSlotPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InventoryExtension), nameof(InventoryExtension.IsItemEquipped));
        }

        [PatchPrefix]
        static bool Prefix(InventoryController inventoryController, Item item, ref bool __result)
        {
            if (item is CompoundItem compoundItem && compoundItem.AllSlots.Any(s => s is ArmorSlot))
            {
                __result = false; // return false so that the armor slot acts as if its unequipped (like in stash)
                return false;
            }
            return true; // continue original logic for anything that is not an armor slot
        }
    }
}
