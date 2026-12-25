// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Shared._Trauma.Heretic.Components.Side;
namespace Content.Goobstation.Client._Trauma.Heretic.SpriteOverlay;

public sealed partial class CurioShieldOverlaySystem : SpriteOverlaySystem<UnfathomableCurioShieldComponent>
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<UnfathomableCurioShieldComponent, AfterAutoHandleStateEvent>((uid, comp, _) =>
            AddOverlay(uid, comp));
    }
}
