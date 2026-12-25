// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.EntityConditions;
using Content.Goobstation.Shared._Trauma.Heretic.Components;
using Content.Goobstation.Shared._Trauma.Heretic.Systems;
namespace Content.Goobstation.Shared._Trauma.Heretic.EntityConditions;

/// <summary>
/// Checks if mind (heretic) has their heretical objectives completed
/// </summary>
public sealed partial class HereticObjectivesCompleteCondition : EntityConditionBase<HereticObjectivesCompleteCondition>
{
    public override string EntityConditionGuidebookText(IPrototypeManager prototype)
        => string.Empty;
}

public sealed partial class HereticObjectivesCompleteConditionSystem : EntityConditionSystem<HereticComponent, HereticObjectivesCompleteCondition>
{
    [Dependency] private SharedHereticSystem _heretic = default!;

    protected override void Condition(Entity<HereticComponent> ent, ref EntityConditionEvent<HereticObjectivesCompleteCondition> args)
    {
        args.Result = _heretic.ObjectivesAllowAscension(ent);
    }
}
