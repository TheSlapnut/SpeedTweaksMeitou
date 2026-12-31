# SpeedTweaks for Meitou

A C# rewrite of the Kenshi mod **SpeedTweaks** for [MeitouClient](https://github.com/VlcekM/MeitouClient).
Also on the Steam Workshop: [[Meitou] Speedtweaks](https://steamcommunity.com/sharedfiles/filedetails/?id=3866957524).

## What it does

It adds speed multipliers you can change in the game. Each starts at 10x and goes from 0 to 1000.

- Mining, research, refining, crafting, farming and construction speed
- Training dummy XP
- Wind generator output and fuel efficiency
- Machine input and output capacity
- Bed healing and knockout recovery
- Optional NPC support, off by default

It is untested in multiplayer.

## Requirements

- MeitouClient 0.58.0 or newer
- RE_Kenshi and the original mod are not needed. This port does nothing in the original Kenshi or with RE_Kenshi.

## Install

1. Copy the inner `SpeedTweaksMeitou` folder from this repo into Kenshi's `mods` folder, so that you get
   `Kenshi\mods\SpeedTweaksMeitou\meitou.json`.
2. Turn on **SpeedTweaksMeitou** in the Meitou launcher.
3. In the game, open Settings > Mods > SpeedTweaksMeitou.

Use this copy or the Workshop one, not both.

**Before you remove the mod:** empty any machines that hold more than their normal capacity, or the extra stock is lost when the save loads.

## What changed in the port

- The original's native RE_Kenshi plugin was rewritten in C# for Meitou.
- An old `SpeedTweaks.ini` is not read. Set your values once in the menu.

[README.txt](SpeedTweaksMeitou/README.txt) in the mod folder explains how some settings behave.

## Build it yourself

With the .NET 11 SDK:

```powershell
dotnet build SpeedTweaksMeitou\source -c Release
```

Then copy `SpeedTweaksMeitou\source\bin\Release\net11.0\SpeedTweaksMeitou.dll` into the `SpeedTweaksMeitou` mod folder.

## Credits

- Original mod: [SpeedTweaks (RE_Kenshi)](https://steamcommunity.com/sharedfiles/filedetails/?id=3728608989) by **requizm**. This rewrite was
  made with their permission.

## License

The port's own code (`SpeedTweaksMeitou\source` and `SpeedTweaksMeitou.dll`) is under the GNU General Public License, version 3 or, at your
option, any later version. The text is in [LICENSE](LICENSE).

It does not cover requizm's original SpeedTweaks plugin, which is not included here.
