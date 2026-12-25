// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.FixedPoint;
using Content.Shared.IdentityManagement;
using Content.Goobstation.Shared._Trauma.Heretic.Components.Side;
using Content.Goobstation.Shared._Trauma.Heretic.Systems.Side;
namespace Content.Goobstation.Server._Trauma.Heretic.Systems;

public sealed partial class ShadowCloakSystem : SharedShadowCloakSystem
{
    [Dependency] private IdentitySystem _identity = default!;

    private static readonly TimeSpan SustainedDamageReductionInterval = TimeSpan.FromSeconds(1);
    private TimeSpan _nextUpdate = TimeSpan.Zero;

    protected override void Startup(Entity<ShadowCloakedComponent> ent)
    {
        base.Startup(ent);

        _identity.QueueIdentityUpdate(ent);
    }

    protected override void Shutdown(Entity<ShadowCloakedComponent> ent)
    {
        base.Shutdown(ent);

        _identity.QueueIdentityUpdate(ent);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var now = Timing.CurTime;

        if (_nextUpdate > now)
            return;

        _nextUpdate = now + SustainedDamageReductionInterval;

        var shadowCloakedQuery = EntityQueryEnumerator<ShadowCloakEntityComponent>();
        while (shadowCloakedQuery.MoveNext(out _, out var comp))
        {
            comp.SustainedDamage =
                FixedPoint2.Max(comp.SustainedDamage - comp.SustainedDamageReductionRate, FixedPoint2.Zero);
        }
    }
}
