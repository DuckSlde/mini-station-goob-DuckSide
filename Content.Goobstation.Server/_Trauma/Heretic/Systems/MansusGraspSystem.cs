// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.StatusEffectNew.Components;
using Content.Shared._Trauma.Heretic;
using Content.Goobstation.Shared._Trauma.Heretic.Components.Side;
using Content.Goobstation.Shared._Trauma.Heretic.Events;
using Content.Goobstation.Shared._Trauma.Heretic.Systems;
namespace Content.Goobstation.Server._Trauma.Heretic.Systems;

public sealed class MansusGraspSystem : SharedMansusGraspSystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<StatusEffectContainerComponent, ParentPacketReceiveAttemptEvent>(OnPacket);
        SubscribeLocalEvent<MansusGraspUpgradeComponent, AfterTouchSpellAbilityUsedEvent>(OnAfterTouchSpell);
    }

    private void OnAfterTouchSpell(Entity<MansusGraspUpgradeComponent> ent, ref AfterTouchSpellAbilityUsedEvent args)
    {
        EntityManager.AddComponents(args.TouchSpell, ent.Comp.AddedComponents);
    }

    private void OnPacket(Entity<StatusEffectContainerComponent> ent, ref ParentPacketReceiveAttemptEvent args)
    {
        if (Status.HasStatusEffect(ent, GraspAffectedStatus))
            args.Cancelled = true;
    }
}
