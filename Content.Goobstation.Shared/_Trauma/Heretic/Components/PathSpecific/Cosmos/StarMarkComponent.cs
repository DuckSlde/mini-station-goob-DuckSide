// SPDX-License-Identifier: AGPL-3.0-or-later
using Content.Shared._Trauma.Heretic.Components;

namespace Content.Goobstation.Shared._Trauma.Heretic.Components.PathSpecific.Cosmos;

[RegisterComponent, NetworkedComponent]
public sealed partial class StarMarkComponent : BaseSpriteOverlayComponent
{
    [DataField]
    public override SpriteSpecifier? Sprite { get; set; } =
        new SpriteSpecifier.Rsi(new ResPath("_Goobstation/Heretic/Effects/effects.rsi"), "cosmic_ring");

    public override Enum Key { get; set; } = StarMarkKey.Key;
}

public enum StarMarkKey : byte
{
    Key,
}
