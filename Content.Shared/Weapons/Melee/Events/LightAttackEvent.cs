// SPDX-License-Identifier: MIT

using Robust.Shared.Map;
using Robust.Shared.Serialization;

namespace Content.Shared.Weapons.Melee.Events;

/// <summary>
/// Raised when a light attack is made.
/// </summary>
[Serializable, NetSerializable]
public sealed class LightAttackEvent : AttackEvent
{
    public readonly NetEntity? Target;
    public readonly NetEntity Weapon;

    // Trauma - whether the attack was started with a left click and whether it can be parried
    public readonly bool IsLeftClick;
    public readonly bool CanParry;

    public LightAttackEvent(NetEntity? target, NetEntity weapon, NetCoordinates coordinates, bool isLeftClick = true, bool canParry = true) : base(coordinates)
    {
        Target = target;
        Weapon = weapon;
        IsLeftClick = isLeftClick;
        CanParry = canParry;
    }
}