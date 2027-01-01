# LMSP - Let Me Switch Plates (SPT 5.0.x port)

A client-side mod that lets you add or remove armor plates while the armor remains equipped.

This is a port of the original **LetMeSwitchPlates** mod by **nessu1n**. The original plugin identity (`nessu1n.LMSP`) is retained.

## Compatibility

- Target: SPT 5.0.x, including SPT 5.0.1 / EFT client `1.3.5.1.48982`
- Runtime: .NET 10 / BepInEx 6 IL2CPP (BepInXDX)
- Dependencies: SPT 5 client modules and SPT core

## Build and install

Install the **.NET 10 SDK** and make sure SPT 5.0.1 is installed. Close the game before building, then run one command from this folder:

```powershell
.\build.ps1 -SptRoot "C:\SPT 5.0"
```

Change the path if your SPT installation is somewhere else. The script restores the official SPT 5 package references, builds `LMSP.dll`, and deploys it to:

```text
BepInEx\plugins\LMSP\LMSP.dll
```

The script can also be run without arguments when SPT is installed at `C:\SPT 5.0`.

## What changed for SPT 5

- Retargeted the project to `net10.0`.
- Replaced direct references to legacy game/BepInEx DLLs with official SPT 5 NuGet packages.
- Replaced `BaseUnityPlugin` / `Awake()` with `BasePlugin` / `Load()`.
- Updated `SPT.Reflection.Patching` to `SPTushonka.Reflection.Patching`.
- Added the SPT core dependency and patch summary logging.
- Kept the original plate-slot behavior: when an item contains an `ArmorSlot`, `InventoryExtension.IsItemEquipped` reports it as unequipped.

## Test checklist

1. Confirm the BepInEx log contains `LMSP 1.0.2 loaded for SPT 5.0.x.` and an LMSP patch summary.
2. Equip armor with removable plates.
3. Open its inspection/modification view and remove a plate without unequipping or moving the armor.
4. Add a different plate to the same armor.
5. Confirm ordinary equipped items are still treated as equipped and no inventory transaction errors appear.

This port still needs compilation and in-game validation on SPT 5.0.1. Report the first build error or relevant `LogOutput.log` output so the SPT 5.0.1 interop signature can be adjusted if necessary.

## Credits

- Original mod: [nessu1n/LetMeSwitchPlates](https://github.com/nessu1n/LetMeSwitchPlates)
- SPT 5.0.1: [SP-Tushonka/build](https://github.com/sp-tushonka/build/releases/tag/5.0.1)
- SPT client modding documentation: [SP-Tushonka Wiki](https://wiki.sp-tushonka.com/modding/SPT_50_Modding)

## License note

The upstream repository did not include a license file. This port therefore does not add or claim a license. Keep the original author attribution and obtain permission from the original author before redistributing the modified source or binaries.
