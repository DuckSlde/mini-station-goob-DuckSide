// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Shared.EntityEffects.Effects.Atmos;

// Trauma-Station port.
public sealed partial class Flammable
{
    /// <summary>
    /// How much of the target's fire protection this effect ignores, from 0 to 1.
    /// </summary>
    [DataField]
    public float FireProtectionPenetration;
}
