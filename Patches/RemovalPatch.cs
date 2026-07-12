using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Linq;
using System.Reflection;

namespace LMSP.Patches
{
    internal class RemovalPatch : ModulePatch // all patches must inherit ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // Target the hidden static method in EFT.InventoryLogic.Inventory
            return AccessTools.Method(typeof(GClass3373), nameof(GClass3373.IsItemEquipped));
        }

        [PatchPrefix]
        static bool Prefix(InventoryController inventoryController, Item item, ref bool __result)
        {
            if (item is CompoundItem compoundItem && compoundItem.AllSlots.Any(s => s is GClass3125))
            {
                __result = false; // return false so that the armor acts as if its unequipped (like in stash)
                return false;
            }
            return true; // continue original logic for anything that is not an armor slot
        }
    }
}
