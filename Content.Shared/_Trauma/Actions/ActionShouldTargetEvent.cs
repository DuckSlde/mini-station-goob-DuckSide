// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Shared._Trauma.Actions;

/// <summary>
/// Should this action be triggered instantly or targeted by user.
/// Will fail anyway if action doesn't have TargetActionComponent,
/// but can be triggered normally if <paramref name="ShouldTarget"/> is false.
/// </summary>
[ByRefEvent]
public record struct ActionShouldTargetEvent(bool ShouldTarget = true);
