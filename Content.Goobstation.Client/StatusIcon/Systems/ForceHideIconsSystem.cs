// SPDX-FileCopyrightText: 2026 Goob Station Contributors
//
// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Client._Trauma.Heretic.Systems;
using Content.Goobstation.Shared.StatusIcon.Components;
using Content.Shared.StatusIcon.Components;
using Robust.Client.Player;

namespace Content.Goobstation.Client.StatusIcon.Systems;

public sealed partial class ForceHideIconsSystem : EntitySystem
{
    [Dependency] private IPlayerManager _player = default!;

    [SubscribeLocalEvent(after: [typeof(GhoulSystem)])]
    private void OnGetStatusIcons(ref GetStatusIconsEvent args)
    {
        if (args.Uid != _player.LocalEntity && HasComp<ForceHideIconsComponent>(args.Uid))
            args.StatusIcons.Clear();
    }
}
