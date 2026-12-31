using HarmonyLib;
using Meitou.Data.Gameplay.Construction;
using Meitou.Simulation;
using Meitou.Simulation.Production;

namespace SpeedTweaksMeitou;

/// <summary>
/// Machine capacities. Everything in the game reads a slot's own <c>Recipe.Capacity</c>, so that copy is what changes; the record it came from
/// (<see cref="MachineData"/>, shared by every machine of the kind) stays as loaded and is always the base of the sum.
/// </summary>
static class Capacity
{
    static readonly AccessTools.FieldRef<InputSlot, RecipeInput> InputRecipe =
        AccessTools.FieldRefAccess<InputSlot, RecipeInput>("<Recipe>k__BackingField");
    static readonly AccessTools.FieldRef<OutputSlot, RecipeOutput> OutputRecipe =
        AccessTools.FieldRefAccess<OutputSlot, RecipeOutput>("<Recipe>k__BackingField");

    /// <summary>Sets every machine's capacities to the current settings.</summary>
    public static void ApplyAll(World world)
    {
        bool changed = false;
        foreach (var m in world.Machines.All) changed |= Apply(m, Rates.Now.Covers(world, m));
        if (changed) world.Machines.Touch();
    }

    /// <summary>Sets one machine's capacities: scaled when <paramref name="covered"/>, else the game's own. True when something changed.</summary>
    public static bool Apply(Machine m, bool covered)
    {
        bool changed = false;
        var data = m.Data;
        for (int i = 0; i < m.Inputs.Length && i < data.Inputs.Count; i++)
        {
            int want = covered ? Scale(data.Inputs[i].Capacity, Rates.Now.InputCapacity) : data.Inputs[i].Capacity;
            ref var recipe = ref InputRecipe(m.Inputs[i]);
            if (recipe.Capacity == want) continue;

            recipe = recipe with { Capacity = want };
            changed = true;
        }

        if (m.Output is { } output && data.Output is { } made && Rates.HasScaledOutput(m))
        {
            int want = covered ? Scale(made.Capacity, Rates.Now.OutputCapacity) : made.Capacity;
            ref var recipe = ref OutputRecipe(output);
            if (recipe.Capacity != want)
            {
                recipe = recipe with { Capacity = want };
                changed = true;
            }
        }

        return changed;
    }

    /// <summary>The original's rule: a multiplier below 1 counts as 1 (capacity never shrinks), and the result is rounded.</summary>
    static int Scale(int capacity, float mult) =>
        capacity < 1 ? capacity : (int)Math.Min(int.MaxValue / 2, Math.Round(capacity * (double)Math.Max(1, mult)));
}
