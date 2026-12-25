// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.EntityConditions;

namespace Content.Server.Tiles;

// Trauma-Station port: the effects are applied only to entities that pass the conditions.
public sealed partial class TileEntityEffectComponent
{
    /// <summary>
    /// Conditions the stepping entity has to meet, checked with the stepper as the source.
    /// </summary>
    [DataField]
    public EntityCondition[]? Conditions;
}
