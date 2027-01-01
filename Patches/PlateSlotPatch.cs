using System.Linq;
using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace LMSP.Patches;

internal sealed class PlateSlotPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(InventoryExtension), nameof(InventoryExtension.IsItemEquipped));
    }

    [PatchPrefix]
    private static bool Prefix(Item item, ref bool __result)
    {
        if (item is CompoundItem compoundItem && compoundItem.AllSlots.Any(slot => slot is ArmorSlot))
        {
            // Treat armor containing plate slots as unequipped so the plates can be changed in place.
            __result = false;
            return false;
        }

        return true;
    }
}
