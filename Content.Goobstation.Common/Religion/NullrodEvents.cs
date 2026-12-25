// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Goobstation.Common.Religion;

public sealed class TouchSpellDenialRelayEvent : CancellableEntityEventArgs;

/// <summary>
/// Raised on the target before a touch spell is cast on them, to check if they meet the requirements for casting.
/// </summary>
[ByRefEvent]
public record struct BeforeCastTouchSpellEvent(EntityUid Target, bool DoEffects = true, bool Cancelled = false);

/// <summary>
/// Raised on an entity to find out if it is weak to holy and if it should take holy damage from itself.
/// </summary>
[ByRefEvent]
public record struct UserShouldTakeHolyEvent(EntityUid Target, bool WeakToHoly = false, bool ShouldTakeHoly = false);
