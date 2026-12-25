// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Body.Part;
using Content.Shared.EntityConditions;

namespace Content.Goobstation.Shared._Trauma.EntityConditions;

/// <summary>
/// Mini stand-in for Trauma's component whitelists over its organ-based body: severed hands,
/// arms and legs carry the HandOrgan, Arm and Leg components there, while ours are regular
/// body parts told apart by <see cref="BodyPartComponent.PartType"/>.
/// </summary>
public sealed partial class BodyPartCondition : EntityConditionBase<BodyPartCondition>
{
    [DataField(required: true)]
    public List<BodyPartType> PartTypes = new();

    public override string EntityConditionGuidebookText(IPrototypeManager prototype)
        => Loc.GetString("entity-condition-guidebook-body-part",
            ("invert", Inverted),
            ("parts", string.Join(", ", PartTypes)));
}

public sealed partial class BodyPartConditionSystem : EntityConditionSystem<BodyPartComponent, BodyPartCondition>
{
    protected override void Condition(Entity<BodyPartComponent> entity, ref EntityConditionEvent<BodyPartCondition> args)
    {
        args.Result = args.Condition.PartTypes.Contains(entity.Comp.PartType);
    }
}
