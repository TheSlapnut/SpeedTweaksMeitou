using Meitou.Data.Gameplay.Construction;
using Meitou.Simulation;
using Meitou.Simulation.Production;

namespace SpeedTweaksMeitou;

/// <summary>
/// The multipliers the simulation runs on: a copy of <see cref="SpeedTweaksSettings"/>, which the settings page writes from the interface's
/// thread, taken once a tick in a serial step so one tick never sees two values.
/// </summary>
readonly record struct Rates(
    bool Enabled, bool AffectNpcs, float Mining, float Research, float Refinery, float Training, float Crafting, float Farming, float Construction,
    float PowerOutput, float FuelEfficiency, float OutputCapacity, float InputCapacity, float BedHealing, float KnockoutRecovery)
{
    /// <summary>The multipliers in force. Written in serial steps only.</summary>
    public static Rates Now;

    public static Rates Of(SpeedTweaksSettings s) => new(
        s.Enabled, s.AffectNpcs, s.Mining, s.Research, s.Refinery, s.Training, s.Crafting, s.Farming, s.Construction,
        s.PowerOutput, s.FuelEfficiency, s.OutputCapacity, s.InputCapacity, s.BedHealing, s.KnockoutRecovery);

    /// <summary>What a fuel generator's burn is multiplied by; efficiency 0 burns 1000 times more, as in the original.</summary>
    public float FuelBurn => FuelEfficiency > 0 ? 1 / FuelEfficiency : 1000;

    /// <summary>Whether <paramref name="who"/>'s work and body are sped up.</summary>
    public bool Covers(World world, CharacterCold who) =>
        Enabled && (AffectNpcs || who.IsPlayer || world.Players.Of(who.Faction) is not null);

    /// <summary>Whether things owned by the faction <paramref name="owner"/> are sped up.</summary>
    public bool Covers(World world, int owner) => Enabled && (AffectNpcs || world.Players.Of(owner) is not null);

    /// <summary>Whether the machine is sped up when nobody works it; a rock or an NPC town's machine has no site in the registry.</summary>
    public bool Covers(World world, Machine m) =>
        Enabled && (AffectNpcs || world.Buildings.Find(m.Site) is { } site && world.Players.Of(site.Owner) is not null);

    /// <summary>
    /// The multiplier of a producer's work: BuildingFunction 1 and 27 mine, 4 and 14 refine, the original's split. A farm's function is 1 too, so
    /// it is told apart first. Anything else (rain collectors, storages) stays as it is.
    /// </summary>
    public float Producer(Machine m) => m.Farm is not null ? 1 : m.Data.Function switch
    {
        MachineData.MineFunction or MachineData.NaturalMineFunction => Mining,
        MachineData.RefineryFunction or MachineData.ItemFurnaceFunction => Refinery,
        _ => 1,
    };

    /// <summary>Whether the machine's output holds more: mines and refineries, not farms.</summary>
    public static bool HasScaledOutput(Machine m) => m.Farm is null
        && m.Data.Function is MachineData.MineFunction or MachineData.NaturalMineFunction or MachineData.RefineryFunction or MachineData.ItemFurnaceFunction;
}
