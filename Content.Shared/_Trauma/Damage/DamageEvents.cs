// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Damage;

namespace Content.Shared._Trauma.Damage;

/// <summary>
/// Raised on an entity taking damage from the HealthChangeEntityEffect system.
/// </summary>
[ByRefEvent]
public record struct OnHealthChangeEvent(DamageSpecifier Damage);

/// <summary>
/// Raised on an entity after it has taken immediate stamina damage.
/// Overtime stamina damage from batong etc is not counted.
/// </summary>
[ByRefEvent]
public record struct TookStaminaDamageEvent(EntityUid Target, EntityUid? Source, float Amount);

/// <summary>
/// Raised on an entity before it is healed by a life steal effect, can be used to block it.
/// </summary>
[ByRefEvent]
public record struct LifeStealHealEvent;
