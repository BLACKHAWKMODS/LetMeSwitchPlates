using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;

namespace LMSP.Patches
{
    internal class ArmorSlotPatch : ModulePatch // all patches must inherit ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GClass3125), nameof(GClass3125.CanAcceptRaid));
        }


        [PatchPrefix]
        static bool Prefix(ref bool __result, ref InventoryError error)
        {
            error = null;
            __result = true;
            return false; // returning true allows the original code to run, returning false skips the original code
        }

    }
}
