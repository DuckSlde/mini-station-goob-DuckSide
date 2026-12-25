// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Body.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Shared._Trauma.Nutrition;

/// <summary>
/// Raised on the mob that ate food just before it gets deleted.
/// User is different from the event target if being force fed.
/// </summary>
[ByRefEvent]
public readonly record struct FullyAteEvent(EntityUid Food, EntityUid User);

/// <summary>
/// Raised on a solution's entity to find metabolism groups that should be skipped this update.
/// Kept from the previous (pre-Trauma) heretic implementation, see MetabolizerSystem.
/// </summary>
[ByRefEvent]
public record struct ExcludeMetabolismGroupsEvent(
    EntityUid Metabolizer,
    List<ProtoId<MetabolismGroupPrototype>>? Groups = null);
