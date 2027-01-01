using BepInEx;
using BepInEx.Unity.IL2CPP;
using LMSP.Patches;
using SPTushonka.Reflection.Patching;

namespace LMSP;

[BepInPlugin("nessu1n.LMSP", "LMSP", "1.0.2")]
[BepInDependency("com.sptushonka.core", "~5.0.0")]
public sealed class Plugin : BasePlugin
{
    public override void Load()
    {
        Log.LogInfo("LMSP 1.0.2 loaded for SPT 5.0.x.");

        new PlateSlotPatch().Enable();
        ModulePatch.Summarise("LMSP");
    }
}
