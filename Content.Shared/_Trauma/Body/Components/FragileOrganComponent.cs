// SPDX-License-Identifier: AGPL-3.0-or-later

using Robust.Shared.GameStates;

namespace Content.Shared._Trauma.Body.Components;

/// <summary>
/// Gibbs the organ when it is removed from a body.
/// Used by heretics to stop ghoul organs from being harvested.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class FragileOrganComponent : Component;
