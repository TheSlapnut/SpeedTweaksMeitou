using HarmonyLib;
using Meitou.Data.Gameplay.Construction;
using Meitou.Simulation;
using Meitou.Simulation.Bodies;
using Meitou.Simulation.Construction;
using Meitou.Simulation.Production;

namespace SpeedTweaksMeitou;

/// <summary>
/// The Harmony patches, one per place the RE_Kenshi plugin hooked. Work steps take the time they cover (<c>dt</c>), so most of them only have that
/// lengthened. Each patch stands alone: a game update that renames one method costs that one feature, with a line in the log.
/// Harmony binds parameters by name, so the parameter names here are the game's.
/// </summary>
static class Patches
{
    /// <summary>Applies every patch; returns the features whose game method could not be patched.</summary>
    public static List<string> Apply(Harmony harmony, Action<string> logError)
    {
        var failed = new List<string>();
        var output = new[] { typeof(World), typeof(Machine), typeof(BuildSite), typeof(float) };

        Patch("mining, refinery, crafting and farm work", typeof(ProductionSystem), "WorkStep", prefix: nameof(OperatorWork));
        Patch("unattended mines and refineries", typeof(ProductionSystem), "ProduceStep", prefix: nameof(UnattendedWork));
        Patch("item furnace", typeof(ProductionSystem), "FurnaceStep", prefix: nameof(FurnaceWork));
        Patch("research", typeof(ProductionSystem), "ResearchStep", prefix: nameof(ResearchWork));
        Patch("training", typeof(ProductionSystem), "TrainingXp", prefix: nameof(TrainingWork));
        Patch("crop growth", typeof(ProductionSystem), "FarmTick", prefix: nameof(FarmBefore), finalizer: nameof(FarmAfter));
        Patch("crop growth in unloaded zones", typeof(ProductionSystem), "TimeSkip", prefix: nameof(FarmBefore), finalizer: nameof(FarmAfter));
        Patch("fuel efficiency", typeof(ProductionSystem), "BurnFuel", prefix: nameof(FuelBurn));
        Patch("power output", typeof(ProductionSystem), "Output", output, postfix: nameof(WindOutput));
        Patch("power output of NPC towns", typeof(ProductionSystem), "Generated", postfix: nameof(NpcWindOutput));
        Patch("capacity of new and loaded machines", typeof(ProductionSystem), "Create", postfix: nameof(MachineMade));
        Patch("construction", typeof(ConstructionSystem), "BuildStep", prefix: nameof(BuildBefore), postfix: nameof(BuildAfter));
        Patch("bed healing", typeof(BodySystem), "BedOf", postfix: nameof(BedFactor));
        Patch("knockout recovery", typeof(BodySystem), "TryStartStep", postfix: nameof(Knockout));
        return failed;

        void Patch(string feature, Type type, string method, Type[]? parameters = null, string? prefix = null, string? postfix = null,
            string? finalizer = null)
        {
            try
            {
                var target = AccessTools.DeclaredMethod(type, method, parameters)
                    ?? throw new MissingMethodException(type.FullName, method);
                harmony.Patch(target, Of(prefix), Of(postfix), finalizer: Of(finalizer));
            }
            catch (Exception e)
            {
                failed.Add(feature);
                logError($"{feature}: could not patch {type.Name}.{method}, so this stays at the game's own speed ({e.GetBaseException().Message})");
            }
        }

        static HarmonyMethod? Of(string? name) => name is null ? null : new HarmonyMethod(typeof(Patches), name);
    }

    #region Work

    /// <summary>One operator's tick at a machine, whoever the character is. Operating XP is given elsewhere and stays as it was.</summary>
    static void OperatorWork(World world, CharacterCold cold, Machine m, ref float dt)
    {
        ref readonly var rates = ref Rates.Now;
        if (m.Data.IsResearch || !rates.Covers(world, cold)) return;

        dt *= m.Data.IsCrafting ? rates.Crafting : m.Farm is not null ? rates.Farming : rates.Producer(m);
    }

    /// <summary>A producer working by itself; with an operator the game passes the operator's faction, and <see cref="OperatorWork"/> did it.</summary>
    static void UnattendedWork(World world, Machine m, ref float dt, int? operatorFaction)
    {
        if (operatorFaction is null && Rates.Now.Covers(world, m)) dt *= Rates.Now.Producer(m);
    }

    static void FurnaceWork(World world, Machine m, ref float dt)
    {
        if (Rates.Now.Covers(world, m)) dt *= Rates.Now.Refinery;
    }

    /// <summary>
    /// Research scales the operator's factor instead of the time, so the rate the research window works its time left out from is right too. Only a
    /// player faction's bench researches at all, so there is no owner to test.
    /// </summary>
    static void ResearchWork(ref float s)
    {
        if (Rates.Now.Enabled) s *= Rates.Now.Research;
    }

    static void TrainingWork(World world, CharacterCold cold, ref float dt)
    {
        if (Rates.Now.Covers(world, cold)) dt *= Rates.Now.Training;
    }

    #endregion

    #region Farms

    /// <summary>
    /// Growth is time x yield / growth time and the water drawn time x water rate, so both rates are raised for the length of the call. The time
    /// itself is not: ripe crops would rot that much faster as well. The yield also decides the harvest's size, so it must be put back.
    /// </summary>
    static void FarmBefore(World world, Machine m, out (float Yield, float Water, bool Set) __state)
    {
        __state = (m.Yield, m.WaterRate, false);
        float mult = Rates.Now.Farming;
        if (mult <= 0 || !Rates.Now.Covers(world, m)) return;

        __state.Set = true;
        m.Yield *= mult;
        m.WaterRate *= mult;
    }

    /// <summary>A finalizer, so a throw inside the game's method cannot leave the raised rates behind.</summary>
    static void FarmAfter(Machine m, (float Yield, float Water, bool Set) __state)
    {
        if (__state.Set) (m.Yield, m.WaterRate) = (__state.Yield, __state.Water);
    }

    #endregion

    #region Power and capacity

    static void FuelBurn(World world, Machine m, ref float dt)
    {
        if (Rates.Now.Covers(world, m)) dt *= Rates.Now.FuelBurn;
    }

    static void WindOutput(World world, Machine m, BuildSite? site, ref float __result)
    {
        if (m.Data.IsWind && site is not null && Rates.Now.Covers(world, site.Owner)) __result *= Rates.Now.PowerOutput;
    }

    static void NpcWindOutput(MachineData data, ref float __result)
    {
        if (data.IsWind && Rates.Now is { Enabled: true, AffectNpcs: true }) __result *= Rates.Now.PowerOutput;
    }

    /// <summary>
    /// A machine just made, before a load puts its saved items in: the load cuts stock down to the capacity it finds, so a raised one has to be
    /// there already.
    /// </summary>
    static void MachineMade(World world, BuildSite site, Machine? __result)
    {
        if (__result is not null) Capacity.Apply(__result, Rates.Now.Covers(world, site.Owner));
    }

    #endregion

    #region Construction

    static void BuildBefore(BuildSite site, out float __state) => __state = site.Progress;

    /// <summary>
    /// Adds the rest of the multiplied progress after the game's own step, so engineering XP is not multiplied. The addition stops at the delivered
    /// materials, or a high multiplier would build past them for free, and just short of the target, so the game's next step finishes the building
    /// itself, with everything that hangs on that.
    /// </summary>
    static void BuildAfter(World world, BuildSite site, float __state)
    {
        float step = site.Progress - __state;
        if (step <= 0 || !site.NeedsWork || !Rates.Now.Covers(world, site.Owner)) return;

        float more = step * (Rates.Now.Construction - 1);
        if (more > 0)
        {
            // Work done with no materials left is the game's own allowance (free building, an upgrade that owes nothing): the target is the limit.
            float limit = site.Complete || site.Deliverable <= __state ? site.Target : MathF.Min(site.Target, site.Deliverable);
            more = MathF.Min(more, limit - step * 0.5f - site.Progress);
            if (more <= 0) return;
        }

        site.Progress += more;   // the game's step has just marked the site as changed
    }

    #endregion

    #region Bodies

    /// <summary>The healing factor of the bed a character lies in (parallel: reads only).</summary>
    static void BedFactor(World world, CharacterCold cold, ref (BedKind Kind, float Factor) __result)
    {
        if (__result.Kind != BedKind.None && Rates.Now.Covers(world, cold)) __result.Factor *= Rates.Now.BedHealing;
    }

    /// <summary>
    /// Takes the extra time off the knockout timer as the character's body step begins (parallel: writes only that character). The step itself takes
    /// the normal time off. What else keeps someone down (blood, hunger, a vital part) is untouched.
    /// </summary>
    static void Knockout(World world, CharacterCold cold, MedicalState medical, bool __result, float dt)
    {
        float extra = Rates.Now.KnockoutRecovery - 1;
        if (!__result || extra <= 0 || !medical.Unconscious || medical.Dead || medical.KoTimer <= 0 || !Rates.Now.Covers(world, cold)) return;

        medical.KoTimer = MathF.Max(0, medical.KoTimer - (dt + MathF.Max(0, cold.MedicalBudgetSeconds)) * extra);
    }

    #endregion
}
