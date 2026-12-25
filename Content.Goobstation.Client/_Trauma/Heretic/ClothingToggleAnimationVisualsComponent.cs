// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Shared._Trauma.Heretic.Components;
namespace Content.Goobstation.Client._Trauma.Heretic;

[RegisterComponent]
public sealed partial class ClothingToggleAnimationVisualsComponent : Component
{
    [DataField]
    public ToggleAnimationState State = ToggleAnimationState.All;
}
