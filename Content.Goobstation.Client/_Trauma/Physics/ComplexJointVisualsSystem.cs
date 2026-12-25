// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Shared._Trauma.Physics.ComplexJoint;
namespace Content.Goobstation.Client._Trauma.Physics;

public sealed partial class ComplexJointVisualsSystem : SharedComplexJointVisualsSystem
{
    [Dependency] private IOverlayManager _overlay = default!;

    public override void Initialize()
    {
        base.Initialize();
        _overlay.AddOverlay(new ComplexJointVisualsOverlay(EntityManager, ProtoMan, Timing));
    }

    public override void Shutdown()
    {
        base.Shutdown();
        _overlay.RemoveOverlay<ComplexJointVisualsOverlay>();
    }
}
