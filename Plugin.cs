using BepInEx;
using BepInEx.Logging;
using LMSP.Patches;

namespace LMSP
{

    [BepInPlugin("nessu1n.LMSP", "LMSP", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource LogSource;

        private void Awake()
        {
            LogSource = Logger;
            LogSource.LogInfo("LMSP loaded!");

            new PlateSlotPatch().Enable();
        }
    }
}
