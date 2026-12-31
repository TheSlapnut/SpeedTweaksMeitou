using Meitou.Modding;

namespace SpeedTweaksMeitou;

/// <summary>
/// The Settings > Mods page. Names, order, range (0 to 1000 in steps of 0.1) and defaults (10x, NPCs off) are the RE_Kenshi plugin's.
/// The game saves each value under its property name: renaming a property loses the player's value.
/// Server = true: in multiplayer the host's values apply to everyone.
/// </summary>
public sealed class SpeedTweaksSettings
{
    const double Least = 0, Most = 1000, Notch = 0.1;
    const string Work = "Work speed", Output = "Power and capacity", Body = "Recovery";

    [Setting("Enable SpeedTweaks", Hint = "Turns every multiplier below on or off.", Server = true)]
    public bool Enabled { get; set; } = true;

    [Setting("Affect NPCs", Hint = "Off: only your own characters and buildings. On: everyone in the world.", Server = true)]
    public bool AffectNpcs { get; set; }

    [Setting("Mining", Hint = "Ore and stone, at built mines and natural rocks.", Min = Least, Max = Most, Step = Notch, SubGroup = Work, Server = true)]
    public float Mining { get; set; } = 10;

    [Setting("Research", Hint = "Work at research benches.", Min = Least, Max = Most, Step = Notch, SubGroup = Work, Server = true)]
    public float Research { get; set; } = 10;

    [Setting("Refinery", Hint = "Refineries, processors and the item furnace.", Min = Least, Max = Most, Step = Notch, SubGroup = Work, Server = true)]
    public float Refinery { get; set; } = 10;

    [Setting("Training", Hint = "XP from training dummies. Each dummy keeps its level cap.", Min = Least, Max = Most, Step = Notch, SubGroup = Work, Server = true)]
    public float Training { get; set; } = 10;

    [Setting("Crafting", Hint = "Smithing, armour, clothing, robotics, cooking benches.", Min = Least, Max = Most, Step = Notch, SubGroup = Work, Server = true)]
    public float Crafting { get; set; } = 10;

    [Setting("Farming", Hint = "Crop growth, harvesting and clearing. Water is drawn faster to match, so a crop costs the same water.", Min = Least, Max = Most, Step = Notch, SubGroup = Work, Server = true)]
    public float Farming { get; set; } = 10;

    [Setting("Construction", Hint = "Building and repairing. Materials are still needed.", Min = Least, Max = Most, Step = Notch, SubGroup = Work, Server = true)]
    public float Construction { get; set; } = 10;

    [Setting("Power output", Hint = "Wind generators.", Min = Least, Max = Most, Step = Notch, SubGroup = Output, Server = true)]
    public float PowerOutput { get; set; } = 10;

    [Setting("Fuel efficiency", Hint = "Fuel generators burn this many times less fuel. 0 burns 1000 times more.", Min = Least, Max = Most, Step = Notch, SubGroup = Output, Server = true)]
    public float FuelEfficiency { get; set; } = 10;

    [Setting("Output capacity", Hint = "How much a mine or refinery holds before it stops.", Min = Least, Max = Most, Step = Notch, SubGroup = Output, Server = true)]
    public float OutputCapacity { get; set; } = 10;

    [Setting("Input capacity", Hint = "How much material, water or fuel a machine holds.", Min = Least, Max = Most, Step = Notch, SubGroup = Output, Server = true)]
    public float InputCapacity { get; set; } = 10;

    [Setting("Bed healing", Hint = "Wounds healing in a bed.", Min = Least, Max = Most, Step = Notch, SubGroup = Body, Server = true)]
    public float BedHealing { get; set; } = 10;

    [Setting("Knockout recovery", Hint = "How fast a knockout runs out. 1 or less leaves it as it is.", Min = Least, Max = Most, Step = Notch, SubGroup = Body, Server = true)]
    public float KnockoutRecovery { get; set; } = 10;
}
