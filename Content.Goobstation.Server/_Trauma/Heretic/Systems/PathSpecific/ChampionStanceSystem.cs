// SPDX-License-Identifier: AGPL-3.0-or-later

using System.Linq;

using Content.Shared.Body;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.FixedPoint;
using Robust.Shared.Prototypes;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Components;
using Content.Shared.Mobs.Systems;
using Content.Shared.Movement.Systems;
using Content.Goobstation.Server._Trauma.Heretic.Components.PathSpecific;
using Content.Shared._Shitmed.Medical.Surgery.Wounds.Components;
using Content.Shared.Body.Events;
using Content.Shared.Body.Organ;
using Content.Shared.Body.Systems;
using Content.Shared._Trauma.Compat;
namespace Content.Goobstation.Server._Trauma.Heretic.Systems.PathSpecific;

public sealed partial class ChampionStanceSystem : EntitySystem
{
    [Dependency] private MobThresholdSystem _threshold = default!;
    [Dependency] private MovementSpeedModifierSystem _movement = default!;
    [Dependency] private SharedBodySystem _body = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ChampionStanceComponent, DamageModifyEvent>(OnDamageModify);
        SubscribeLocalEvent<ChampionStanceComponent, ComponentStartup>(OnChampionStartup);
        SubscribeLocalEvent<ChampionStanceComponent, ComponentShutdown>(OnChampionShutdown);
        // this codebase raises the organ events on the organ itself
        SubscribeLocalEvent<OrganComponent, OrganAddedEvent>(OnOrganInsertedInto);
        SubscribeLocalEvent<OrganComponent, OrganRemovedEvent>(OnOrganRemovedFrom);
    }

    private void OnChampionShutdown(Entity<ChampionStanceComponent> ent, ref ComponentShutdown args)
    {
        if (TerminatingOrDeleted(ent))
            return;

        MakeOrgansRemovable(ent, true);
        _movement.RefreshMovementSpeedModifiers(ent.Owner);
    }

    private void OnChampionStartup(Entity<ChampionStanceComponent> ent, ref ComponentStartup args)
    {
        MakeOrgansRemovable(ent, false);
        _movement.RefreshMovementSpeedModifiers(ent.Owner);
    }

    private void MakeOrgansRemovable(EntityUid uid, bool removable)
    {
        foreach (var part in _body.GetOrgans<WoundableComponent>(uid))
        {
            part.Comp.CanRemove = removable;
            Dirty(part, part.Comp);
        }
    }

    public bool Condition(Entity<ChampionStanceComponent> ent)
    {
        if (!TryComp(ent, out MobThresholdsComponent? thresholdComp))
            return false;

        // this codebase has no soft crit, the critical threshold is used instead
        if (!_threshold.TryGetThresholdForState(ent, MobState.Critical, out var threshold, thresholdComp) &&
            !_threshold.TryGetThresholdForState(ent, MobState.Dead, out threshold, thresholdComp))
            return false;

        return _threshold.CheckVitalDamage(ent.Owner) >= threshold.Value * 0.5f;
    }

    private void OnDamageModify(Entity<ChampionStanceComponent> ent, ref DamageModifyEvent args)
    {
        if (!Condition(ent))
            return;

        var dict = args.OriginalDamage.WoundSeverityMultipliers.ToDictionary();
        foreach (var key in args.OriginalDamage.DamageDict.Keys)
        {
            var type = new ProtoId<DamageTypePrototype>(key);
            dict[type] = dict.GetValueOrDefault(type, FixedPoint2.New(1)) * 0.5f;
        }

        args.Damage.WoundSeverityMultipliers = dict;
    }

    private void OnOrganInsertedInto(Entity<OrganComponent> organ, ref OrganAddedEvent args)
    {
        // can't touch this
        if (!HasComp<ChampionStanceComponent>(args.Body) || !TryComp(organ, out WoundableComponent? woundable))
            return;

        woundable.CanRemove = false;
        Dirty(organ, woundable);
    }

    private void OnOrganRemovedFrom(Entity<OrganComponent> organ, ref OrganRemovedEvent args)
    {
        // can touch this
        if (args.OldBody is not { } body ||
            !HasComp<ChampionStanceComponent>(body) ||
            !TryComp(organ, out WoundableComponent? woundable))
        {
            return;
        }

        woundable.CanRemove = true;
        Dirty(organ, woundable);
    }
}
