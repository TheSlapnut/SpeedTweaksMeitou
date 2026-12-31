using Meitou.Modding;
using Meitou.Simulation;

namespace SpeedTweaksMeitou;

/// <summary>
/// SpeedTweaks for MeitouClient: a C# rewrite of requizm's RE_Kenshi plugin of that name.
/// </summary>
public sealed class SpeedTweaksMod : IMod
{
    public void Initialize(ModContext context)
    {
        var settings = new SpeedTweaksSettings();
        context.AddSettings(settings);   // the player's saved values are on it from here
        Rates.Now = Rates.Of(settings);

        var failed = Patches.Apply(context.Harmony, context.LogError);
        context.AddSystem("rates", _ => new RatesSystem(settings), SystemAnchor.End);
        context.Log(failed.Count == 0 ? "ready, all features on" : $"ready, without: {string.Join("; ", failed)}");
    }
}

/// <summary>
/// Takes the settings over for the simulation, and keeps the machines' capacities at them. Made anew for every world, before its save is read.
/// </summary>
sealed class RatesSystem : ITickSystem
{
    /// <summary>Ticks between two looks for machines whose owner changed (a building bought or sold).</summary>
    const int OwnerCheck = 100;

    readonly SpeedTweaksSettings _settings;

    public RatesSystem(SpeedTweaksSettings settings)
    {
        _settings = settings;
        Rates.Now = Rates.Of(settings);
    }

    public void Inputs(World world, IReadOnlyList<SimCommand> commands)
    {
        var rates = Rates.Of(_settings);
        bool changed = rates != Rates.Now;
        if (changed) Rates.Now = rates;
        if (changed || world.Tick % OwnerCheck == 0) Capacity.ApplyAll(world);
    }
}
