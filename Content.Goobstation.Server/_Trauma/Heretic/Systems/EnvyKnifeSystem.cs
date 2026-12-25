// SPDX-License-Identifier: AGPL-3.0-or-later

using System.Linq;
using Content.Server.Actions;
using Content.Shared.Humanoid;
using Content.Shared.IdentityManagement;
using Content.Shared.Weapons.Melee.Events;
using Content.Goobstation.Shared._Trauma.Heretic.Components.Side;

namespace Content.Goobstation.Server._Trauma.Heretic.Systems;

/// <summary>
/// Trauma hands the victim's look over through the abductor disguise system, which this codebase doesn't have.
/// Here the knife copies the victim's humanoid appearance and name instead,
/// kept until the revert action is used.
/// </summary>
public sealed partial class EnvyKnifeSystem : EntitySystem
{
    [Dependency] private SharedHumanoidAppearanceSystem _humanoid = default!;
    [Dependency] private MetaDataSystem _metaData = default!;
    [Dependency] private IdentitySystem _identity = default!;
    [Dependency] private ActionsSystem _actions = default!;

    [SubscribeLocalEvent]
    private void OnHit(Entity<EnvyKnifeComponent> ent, ref MeleeHitEvent args)
    {
        if (!args.IsHit || args.HitEntities.Count == 0)
            return;

        var victim = args.HitEntities.First();
        if (victim == args.User ||
            !TryComp(args.User, out HumanoidAppearanceComponent? userHumanoid) ||
            HasComp<EnvyKnifeDisguiseComponent>(victim) || // a copy of a copy would never change back
            !TryComp(victim, out HumanoidAppearanceComponent? _))
        {
            return;
        }

        // only the look worn before the first stab is brought back
        if (!TryComp(args.User, out EnvyKnifeDisguiseComponent? disguise))
        {
            disguise = EnsureComp<EnvyKnifeDisguiseComponent>(args.User);
            disguise.OriginalName = Name(args.User);
            disguise.OriginalAppearance = _humanoid.CaptureAppearance(args.User, userHumanoid);
        }

        _humanoid.CloneAppearance(victim, args.User);
        _metaData.SetEntityName(args.User, Name(victim));
        _identity.QueueIdentityUpdate(args.User);

        if (disguise.RevertAction == null &&
            _actions.AddAction(args.User, ref disguise.RevertAction, ent.Comp.RevertAction))
        {
            _actions.SetEntityIcon(disguise.RevertAction.Value, args.User);
        }
    }

    [SubscribeLocalEvent]
    private void OnDisguiseRevert(Entity<EnvyKnifeDisguiseComponent> ent, ref DisguiseRevertEvent args)
    {
        if (ent.Comp.OriginalAppearance is not { } appearance || ent.Comp.OriginalName is not { } name)
            return;

        _humanoid.RestoreAppearance(ent.Owner, appearance);
        _metaData.SetEntityName(ent, name, raiseEvents: args.RaiseRenameEvents);
        _identity.QueueIdentityUpdate(ent);

        _actions.RemoveAction(ent.Comp.RevertAction);
        RemComp(ent, ent.Comp);
    }
}
