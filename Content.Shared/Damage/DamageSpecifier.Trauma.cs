// SPDX-License-Identifier: AGPL-3.0-or-later

using Robust.Shared.Serialization;

namespace Content.Shared.Damage;

/// <summary>
/// Trauma - extra damage metadata used by the ported heretic code.
/// </summary>
public sealed partial class DamageSpecifier
{
    /// <summary>
    /// Flags describing how this damage was dealt.
    /// </summary>
    [DataField]
    public DamageFlags Flags = DamageFlags.None;

    public bool HasFlag(DamageFlags flag)
    {
        return (Flags & flag) != 0;
    }

    [Flags, Serializable, NetSerializable]
    public enum DamageFlags : byte
    {
        None = 0,
        // Damage dealt while user was aiming directly at target
        PreciseHit = 1 << 0,
        // Damage dealt by martial art combo
        MartialArtCombo = 1 << 1,
        // Damage cannot be blocked/parried
        NoParry = 1 << 2,
    }
}
