// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Goobstation.Shared._Trauma.Heretic.Components.PathSpecific.Void;

[RegisterComponent, NetworkedComponent]
public sealed partial class VoidPrisonComponent : Component
{
    [DataField]
    public EntProtoId EndEffect = "EffectVoidPrisonEnd";
}
