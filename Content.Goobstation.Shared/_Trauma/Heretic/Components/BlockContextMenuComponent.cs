// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Whitelist;
namespace Content.Goobstation.Shared._Trauma.Heretic.Components;

[RegisterComponent, NetworkedComponent]
public sealed partial class BlockContextMenuComponent : Component
{
    [DataField]
    public EntityWhitelist? Whitelist;

    [DataField]
    public EntityWhitelist? Blacklist;
}
