// SPDX-License-Identifier: AGPL-3.0-or-later

using Robust.Shared.Audio;

namespace Content.Shared.Damage.Components;

// Trauma-Station port. Trauma's IncreaseOnly is left out: our DamageableSystem.ChangeDamage has no such flag.
public sealed partial class DamageOtherOnHitComponent
{
    /// <summary>
    /// Sound played when the thrown entity hits something, like a melee weapon's hit sound.
    /// </summary>
    [DataField]
    public SoundSpecifier? SoundHit;

    /// <summary>
    /// Play <see cref="SoundHit"/> even if the hit entity has its own damage sound.
    /// </summary>
    [DataField]
    public bool ForceSound;
}
