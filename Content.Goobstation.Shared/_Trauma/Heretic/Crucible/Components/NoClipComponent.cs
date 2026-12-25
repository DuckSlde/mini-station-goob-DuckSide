// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Goobstation.Shared._Trauma.Heretic.Crucible.Components;

[RegisterComponent, NetworkedComponent]
public sealed partial class NoClipComponent : Component
{
    [DataField]
    public LocId? ExamineLoc = "crucible-soul-effect-examine-message";
}
