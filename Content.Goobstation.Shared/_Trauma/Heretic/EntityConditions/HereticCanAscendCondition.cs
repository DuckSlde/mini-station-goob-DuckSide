// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.EntityConditions;
using Content.Goobstation.Shared._Trauma.Heretic.Components;
namespace Content.Goobstation.Shared._Trauma.Heretic.EntityConditions;

/// <summary>
/// Checks if mind (heretic) can ascend
/// </summary>
public sealed partial class HereticCanAscendCondition : EntityConditionBase<HereticCanAscendCondition>
{
    public override string EntityConditionGuidebookText(IPrototypeManager prototype)
        => string.Empty;
}

public sealed partial class HereticCanAscendConditionSystem : EntityConditionSystem<HereticComponent, HereticCanAscendCondition>
{
    protected override void Condition(Entity<HereticComponent> ent, ref EntityConditionEvent<HereticCanAscendCondition> args)
    {
        args.Result = ent.Comp.CanAscend;
    }
}
