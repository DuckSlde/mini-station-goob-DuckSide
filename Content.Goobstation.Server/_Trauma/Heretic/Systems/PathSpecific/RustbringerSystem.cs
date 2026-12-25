// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Shared._Trauma.Heretic.Components.PathSpecific.Rust;
using Content.Goobstation.Shared._Trauma.Heretic.Systems.Abilities;
using Robust.Shared.Timing;
namespace Content.Goobstation.Server._Trauma.Heretic.Systems.PathSpecific;

public sealed partial class RustbringerSystem : EntitySystem
{
    [Dependency] private SharedHereticAbilitySystem _ability = default!;
    [Dependency] private IGameTiming _timing = default!;

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var now = _timing.CurTime;

        var rustBringerQuery = EntityQueryEnumerator<RustbringerComponent, TransformComponent>();
        while (rustBringerQuery.MoveNext(out var rustBringer, out var xform))
        {
            if (rustBringer.NextUpdate > now)
                continue;

            rustBringer.NextUpdate = now + rustBringer.Delay;

            if (!_ability.IsTileRust(xform.Coordinates, out _))
                continue;

            Spawn(rustBringer.Effect, xform.Coordinates);
        }
    }
}
