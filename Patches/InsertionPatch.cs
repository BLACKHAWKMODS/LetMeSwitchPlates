using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;

namespace LMSP.Patches
{
    internal class InsertionPatch : ModulePatch // all patches must inherit ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GClass3125), nameof(GClass3125.CanAcceptRaid));
        }


        [PatchPrefix]
        static bool Prefix(GClass3125 __instance, ref bool __result, ref InventoryError error)
        {
            __result = true; // return true early to skip in raid blocks for inserting plates (why is this seperate to removing plates? idk thanks bsg)
            error = null;
            return false;
        }

    }
}
