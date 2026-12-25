// SPDX-License-Identifier: AGPL-3.0-or-later
using Content.Shared._Shitmed.Body.Organ;
using Content.Shared.Body.Components;
using Content.Shared.Body.Part;
using Content.Shared.Body.Systems;
using Content.Shared.EntityConditions;
using Robust.Shared.Prototypes;

namespace Content.Goobstation.Shared._Trauma.EntityConditions;

/// <summary>
/// Mini adaptation of Trauma's <c>HasOrgan</c> condition: organ categories are not ported,
/// so the category is an explicit head / heart switch.
/// Optionally can check nested entity conditions against the organ.
/// </summary>
public sealed partial class HasOrgan : EntityConditionBase<HasOrgan>
{
    [DataField(required: true)]
    public HereticOrgan OrganCategory;

    /// <summary>
    /// Optional conditions the organ must meet.
    /// </summary>
    [DataField]
    public EntityCondition[]? Conditions;

    public override string EntityConditionGuidebookText(IPrototypeManager prototype)
        => Loc.GetString("entity-condition-guidebook-has-organ",
            ("invert", Inverted),
            ("organ", OrganCategory));
}

/// <summary>
/// Stand-in for the organ categories used by the heretic rituals.
/// </summary>
public enum HereticOrgan : byte
{
    Head,
    Heart,
}

public sealed partial class HasOrganConditionSystem : EntityConditionSystem<BodyComponent, HasOrgan>
{
    [Dependency] private SharedBodySystem _body = default!;
    [Dependency] private SharedEntityConditionsSystem _conditions = default!;

    protected override void Condition(Entity<BodyComponent> entity, ref EntityConditionEvent<HasOrgan> args)
    {
        switch (args.Condition.OrganCategory)
        {
            // ours keeps the head as a body part
            case HereticOrgan.Head:
                foreach (var part in _body.GetBodyChildrenOfType(entity.Owner, BodyPartType.Head, entity.Comp))
                {
                    if (_conditions.TryConditions(part.Id, args.Condition.Conditions, args.SourceEnt))
                    {
                        args.Result = true;
                        return;
                    }
                }

                break;
            case HereticOrgan.Heart:
                foreach (var organ in _body.GetBodyOrganEntityComps<HeartComponent>(entity.AsNullable()))
                {
                    if (_conditions.TryConditions(organ.Owner, args.Condition.Conditions, args.SourceEnt))
                    {
                        args.Result = true;
                        return;
                    }
                }

                break;
        }
    }
}
