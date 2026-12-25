// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Shared._Trauma.Heretic.Events;
using Content.Goobstation.Shared._Trauma.Physics.ComplexJoint;
using Robust.Client.Input;
using Robust.Client.Player;
using Robust.Shared.Input;
using Robust.Shared.Map;
namespace Content.Goobstation.Client._Trauma.Physics;

public sealed partial class ContinuousBeamSystem : SharedContinuousBeamSystem
{
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private IEyeManager _eye = default!;
    [Dependency] private IInputManager _input = default!;
    [Dependency] private InputSystem _inputSystem = default!;

    public override void Initialize()
    {
        base.Initialize();

        UpdatesOutsidePrediction = true;
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (!Timing.IsFirstTimePredicted)
            return;

        if (_player.LocalEntity is not { } player)
            return;

        if (!TryGetGun(player, out var gun))
            return;

        var mousePos = _eye.PixelToMap(_input.MouseScreenPosition);

        if (mousePos.MapId == MapId.Nullspace)
            return;

        var keyFunc = gun.Value.Comp.AltFire ? EngineKeyFunctions.UseSecondary : EngineKeyFunctions.Use;
        var requestFire = CanFire(player, gun.Value) && _inputSystem.CmdStates.GetState(keyFunc) == BoundKeyState.Down;

        var coordinates = Xform.ToCoordinates(gun.Value.Owner, mousePos);

        RaisePredictiveEvent(new LaserBeamEndpointPositionEvent(GetNetCoordinates(coordinates), requestFire));
    }
}
