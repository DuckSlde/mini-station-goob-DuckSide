// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Shared._Trauma.Heretic.Systems.PathSpecific.Lock;
namespace Content.Goobstation.Client._Trauma.Heretic.Systems;

public sealed partial class DigitalCamouflageSystem : SharedDigitalCamouflageSystem
{
    [Dependency] private IOverlayManager _overlay = default!;

    public override void Initialize()
    {
        base.Initialize();

        _overlay.AddOverlay(new DigitalCamouflageOverlay());
    }

    public override void Shutdown()
    {
        base.Shutdown();

        _overlay.RemoveOverlay<DigitalCamouflageOverlay>();
    }
}
