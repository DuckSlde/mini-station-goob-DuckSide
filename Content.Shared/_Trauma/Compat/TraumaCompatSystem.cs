// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Damage;
using Content.Shared.Damage.Components;
using Content.Shared.Damage.Systems;
using Content.Shared.Ensnaring;
using Content.Shared.Ensnaring.Components;
using Content.Shared.FixedPoint;
using Content.Shared.Gibbing.Components;
using Content.Shared.Gibbing.Events;
using Content.Shared.Gibbing.Systems;
using Content.Shared.Mobs.Systems;
using Content.Shared.Weapons.Melee;
using Content.Shared.Weapons.Melee.Components;
using Content.Shared._Goobstation.Wizard.FadingTimedDespawn;
using Content.Shared._Shitmed.Medical.Surgery.Traumas.Components;
using Content.Shared._Shitmed.Medical.Surgery.Traumas.Systems;
using Robust.Shared.Timing;

namespace Content.Shared._Trauma.Compat;

/// <summary>
/// Implements the parts of Trauma's system API that our core lacks,
/// see <see cref="TraumaCompatExtensions"/> for the matching extension methods.
/// </summary>
public sealed class TraumaCompatSystem : EntitySystem
{
    [Dependency] private readonly GibbingSystem _gibbing = default!;
    [Dependency] private readonly MobThresholdSystem _threshold = default!;
    [Dependency] private readonly SharedMeleeWeaponSystem _melee = default!;
    [Dependency] private readonly TraumaSystem _trauma = default!;
    [Dependency] private readonly SharedEnsnareableSystem _ensnare = default!;
    [Dependency] private readonly IGameTiming _timing = default!;

    /// <summary>
    /// Trauma API: gib an entity through its <see cref="GibbableComponent"/>.
    /// </summary>
    public HashSet<EntityUid> Gib(EntityUid ent, bool dropGiblets = true)
    {
        var dropped = new HashSet<EntityUid>();

        if (!TryComp<GibbableComponent>(ent, out var gibbable))
            return dropped;

        _gibbing.TryGibEntity(ent,
            (ent, gibbable),
            dropGiblets ? GibType.Gib : GibType.Skip,
            GibContentsOption.Gib,
            out dropped);

        return dropped;
    }

    /// <summary>
    /// Trauma API: makes the entity despawn after <paramref name="lifetime"/>, fading out beforehand.
    /// </summary>
    public void FadeDespawnEntity(EntityUid uid, TimeSpan lifetime, TimeSpan fadeOutTime)
    {
        var comp = Factory.GetComponent<FadingTimedDespawnComponent>();
        comp.Lifetime = (float) lifetime.TotalSeconds;
        comp.FadeOutTime = (float) fadeOutTime.TotalSeconds;
        AddComp(uid, comp, true);
    }

    /// <summary>
    /// Trauma API: puts the weapon on cooldown for one attack.
    /// </summary>
    public void ResetMeleeCooldown(Entity<MeleeWeaponComponent?> ent, EntityUid user)
    {
        if (!Resolve(ent, ref ent.Comp, false))
            return;

        var attackRate = _melee.GetAttackRate(ent, user, ent.Comp);
        if (attackRate.Equals(0f))
            return;

        var minimum = _timing.CurTime + TimeSpan.FromSeconds(1 / attackRate);

        if (minimum < ent.Comp.NextAttack)
            return;

        ent.Comp.NextAttack = minimum;
        DirtyField(ent, ent.Comp, nameof(MeleeWeaponComponent.NextAttack));
    }

    /// <summary>
    /// Trauma API: total damage done to the entity's vital body parts.
    /// </summary>
    public FixedPoint2 CheckVitalDamage(EntityUid uid)
    {
        return TryComp<DamageableComponent>(uid, out var damageable)
            ? _threshold.CheckVitalDamage(uid, damageable)
            : FixedPoint2.Zero;
    }

    /// <summary>
    /// Trauma API: total damage done to the entity's vital body parts.
    /// </summary>
    public FixedPoint2 CheckVitalDamage(Entity<DamageableComponent?> ent)
    {
        return Resolve(ent, ref ent.Comp, false)
            ? _threshold.CheckVitalDamage(ent, ent.Comp)
            : FixedPoint2.Zero;
    }

    /// <summary>
    /// Trauma API: a copy of all damage the entity currently has.
    /// </summary>
    public DamageSpecifier GetAllDamage(EntityUid uid)
    {
        return TryComp<DamageableComponent>(uid, out var damageable)
            ? new DamageSpecifier(damageable.Damage)
            : new DamageSpecifier();
    }

    /// <summary>
    /// Trauma API: lowers the bone's integrity by <paramref name="severity"/>.
    /// </summary>
    public bool DamageBone(Entity<BoneComponent?> bone, FixedPoint2 severity)
    {
        if (severity == 0 || !Resolve(bone, ref bone.Comp, false))
            return false;

        return _trauma.SetBoneIntegrity(bone, bone.Comp.BoneIntegrity - severity, bone.Comp);
    }

    /// <summary>
    /// Trauma API: whether the entity is currently ensnared.
    /// </summary>
    public bool IsEnsnared(Entity<EnsnareableComponent?> ent)
    {
        return Resolve(ent, ref ent.Comp, false) && ent.Comp.IsEnsnared;
    }

    /// <summary>
    /// Trauma API: frees everyone ensnared by <paramref name="ensnaring"/>.
    /// </summary>
    public void ForceFree(EntityUid ensnaring)
    {
        if (TryComp<EnsnaringComponent>(ensnaring, out var component))
            _ensnare.ForceFree(ensnaring, component);
    }
}
