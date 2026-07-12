using BepInEx;
using BepInEx.Logging;
using LMSP.Patches;

namespace LMSP
{
    // first string below is your plugin's GUID, it MUST be unique to any other mod. Read more about it in BepInEx docs. Be sure to update it if you copy this project.
    [BepInPlugin("nessu1n.LMSP", "LMSP", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource LogSource;

        private void Awake()
        {
            LogSource = Logger;
            LogSource.LogInfo("LMSP loaded!");

            // uncomment line(s) below to enable desired example patch, then press F6 to build the project
            // if this solution is properly placed in a YourSPTInstall/Development folder, the compiled plugin will automatically be copied into YourSPTInstall/BepInEx/plugins
            new InsertionPatch().Enable();
            new RemovalPatch().Enable();
        }
    }
}
