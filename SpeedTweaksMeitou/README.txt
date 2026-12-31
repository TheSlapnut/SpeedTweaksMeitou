SpeedTweaks for MeitouClient 1.0.0
A C# rewrite of SpeedTweaks, the RE_Kenshi plugin by requizm (Steam Workshop 3728608989).
Needs MeitouClient 0.58.0 or newer. Does nothing in vanilla Kenshi or RE_Kenshi.

INSTALL
1. Put the SpeedTweaksMeitou folder into Kenshi's own mods folder:
   ...\Steam\steamapps\common\Kenshi\mods\SpeedTweaksMeitou\
2. Turn on SpeedTweaksMeitou in the Meitou launcher's mod list. The original SpeedTweaks is not needed.
3. In the game: Settings > Mods > SpeedTweaksMeitou.

SETTINGS
Every multiplier starts at 10x and goes from 0 to 1000 (click a number to type it). Changes apply at once.
NPCs are left alone until you turn on "Affect NPCs".
Your old SpeedTweaks.ini is not read; set your values once in the menu.

HOW SOME SETTINGS BEHAVE
- Farming speeds up growth, water use and harvesting. Ripe crops rot at the normal pace.
- Construction stops at the materials delivered, however high the multiplier.
- Operating and building give their normal XP per second. Only training dummies give more.
- Knockout recovery of 1 or less, and capacity below 1, change nothing.
- In multiplayer the host's settings apply to everyone.

BEFORE REMOVING THE MOD
Empty machines that hold more than their normal capacity: the game cuts the extra stock when it loads a save without the mod.

IF A FEATURE STOPS AFTER A CLIENT UPDATE
log.txt beside MeitouClient.exe has lines starting "mod       speed-tweaks:" that name the feature. The others keep working.

BUILDING IT YOURSELF
The source folder holds the project. With the .NET 11 SDK: dotnet build -c Release
