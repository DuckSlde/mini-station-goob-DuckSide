// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Server._Trauma.Heretic.Abilities;
using Content.Goobstation.Shared._Trauma.Heretic.Components.PathSpecific.Rust;
using Robust.Shared.Timing;
namespace Content.Goobstation.Server._Trauma.Heretic.Systems.PathSpecific;

public sealed partial class RustObjectsInRadiusSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private HereticAbilitySystem _ability = default!;

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var now = _timing.CurTime;

        var rustChargeQuery = EntityQueryEnumerator<RustObjectsInRadiusComponent, TransformComponent>();
        while (rustChargeQuery.MoveNext(out var uid, out var rust, out var xform))
        {
            if (rust.NextRustTime > now)
                continue;

            rust.NextRustTime = now + rust.RustPeriod;
            _ability.RustObjectsInRadius(_transform.GetMapCoordinates(uid, xform),
                rust.RustRadius,
                rust.TileRune,
                rust.LookupRange,
                rust.RustStrength,
                rust.BreakAlreadyRusted);
        }
    }
}
