// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Damage;
using Content.Shared.Damage.Components;
using Content.Shared.Damage.Systems;
using Content.Shared.Ensnaring;
using Content.Shared.Ensnaring.Components;
using Content.Shared.FixedPoint;
using Content.Shared.Gibbing.Components;
using Content.Shared.Gibbing.Systems;
using Content.Shared.Mobs.Systems;
using Content.Shared.Weapons.Melee;
using Content.Shared.Weapons.Melee.Components;
using Content.Shared._Goobstation.Wizard.FadingTimedDespawn;
using Content.Shared._Shitmed.Medical.Surgery.Traumas.Components;
using Content.Shared._Shitmed.Medical.Surgery.Traumas.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.IoC;
using Robust.Shared.Player;

namespace Content.Shared._Trauma.Compat;

/// <summary>
/// Gives this codebase's systems the API shape that the ported Trauma code expects.
/// Only needed where our core differs from Trauma's core.
/// </summary>
public static class TraumaCompatExtensions
{
    private static TraumaCompatSystem Sys => IoCManager.Resolve<IEntitySystemManager>().GetEntitySystem<TraumaCompatSystem>();

    /// <summary>
    /// Trauma API: gib an entity through its <see cref="GibbableComponent"/>.
    /// </summary>
    public static HashSet<EntityUid> Gib(this GibbingSystem self, EntityUid ent, bool dropGiblets = true, EntityUid? user = null)
    {
        return Sys.Gib(ent, dropGiblets);
    }

    /// <summary>
    /// Trauma API: makes the entity despawn after <paramref name="lifetime"/>, fading out beforehand.
    /// </summary>
    public static void FadeDespawnEntity(
        this SharedFadingTimedDespawnSystem self,
        EntityUid uid,
        TimeSpan lifetime,
        TimeSpan fadeOutTime)
    {
        Sys.FadeDespawnEntity(uid, lifetime, fadeOutTime);
    }

    /// <summary>
    /// Trauma API: melee range check that reports which entity the attack comes from.
    /// Tailed entities are not supported, so the attacker is always the source.
    /// </summary>
    public static bool InRange(
        this SharedMeleeWeaponSystem self,
        EntityUid user,
        EntityUid target,
        float range,
        ICommonSession? session,
        out EntityUid source)
    {
        source = user;
        return self.InRange(user, target, range, session);
    }

    /// <summary>
    /// Trauma API: puts the weapon on cooldown for one attack.
    /// </summary>
    public static void ResetMeleeCooldown(this SharedMeleeWeaponSystem self, Entity<MeleeWeaponComponent?> ent, EntityUid user)
    {
        Sys.ResetMeleeCooldown(ent, user);
    }

    /// <summary>
    /// Trauma API: total damage done to the entity's vital body parts.
    /// </summary>
    public static FixedPoint2 CheckVitalDamage(this MobThresholdSystem self, EntityUid uid)
    {
        return Sys.CheckVitalDamage(uid);
    }

    /// <summary>
    /// Trauma API: total damage done to the entity's vital body parts.
    /// </summary>
    public static FixedPoint2 CheckVitalDamage(this MobThresholdSystem self, Entity<DamageableComponent?> ent)
    {
        return Sys.CheckVitalDamage(ent);
    }

    /// <summary>
    /// Trauma API: a copy of all damage the entity currently has.
    /// </summary>
    public static DamageSpecifier GetAllDamage(this DamageableSystem self, EntityUid uid)
    {
        return Sys.GetAllDamage(uid);
    }

    /// <summary>
    /// Trauma API: lowers the bone's integrity by <paramref name="severity"/>.
    /// </summary>
    public static bool DamageBone(this TraumaSystem self, Entity<BoneComponent?> bone, FixedPoint2 severity)
    {
        return Sys.DamageBone(bone, severity);
    }

    /// <summary>
    /// Trauma API: whether the entity is currently ensnared.
    /// </summary>
    public static bool IsEnsnared(this SharedEnsnareableSystem self, Entity<EnsnareableComponent?> ent)
    {
        return Sys.IsEnsnared(ent);
    }

    /// <summary>
    /// Trauma API: frees everyone ensnared by <paramref name="ensnaring"/>.
    /// </summary>
    public static void ForceFree(this SharedEnsnareableSystem self, EntityUid ensnaring)
    {
        Sys.ForceFree(ensnaring);
    }
}
