// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Body.Components;
using Content.Shared.Chemistry.Components;
using Content.Shared.Chemistry.Reagent;
using Content.Shared.FixedPoint;
using Robust.Shared.Prototypes;

namespace Content.Shared.Body.Systems;

public abstract partial class SharedBloodstreamSystem
{
    /// <summary>
    /// Trauma-compat: removes a certain amount of all reagents except the excluded ones from the bloodstream.
    /// </summary>
    /// <returns>Solution of removed chemicals or null if none were removed.</returns>
    public Solution? FlushChemicals(Entity<BloodstreamComponent?> ent,
        FixedPoint2 quantity,
        params ProtoId<ReagentPrototype>[] excludedReagents)
    {
        if (!Resolve(ent, ref ent.Comp, logMissing: false)
            || !SolutionContainer.ResolveSolution(ent.Owner, ent.Comp.BloodSolutionName, ref ent.Comp.BloodSolution, out var bloodSolution))
            return null;

        var flushedSolution = new Solution();

        for (var i = bloodSolution.Contents.Count - 1; i >= 0; i--)
        {
            var (reagentId, _) = bloodSolution.Contents[i];
            if (ent.Comp.BloodReferenceSolution.ContainsPrototype(reagentId.Prototype) ||
                excludedReagents.Contains(reagentId.Prototype))
            {
                continue;
            }

            var reagentFlushAmount = SolutionContainer.RemoveReagent(ent.Comp.BloodSolution.Value, reagentId, quantity);
            flushedSolution.AddReagent(reagentId, reagentFlushAmount);
        }

        return flushedSolution.Volume == 0 ? null : flushedSolution;
    }
}
