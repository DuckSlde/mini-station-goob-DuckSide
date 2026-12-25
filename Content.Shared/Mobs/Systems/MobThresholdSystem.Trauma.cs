// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Damage.Components;
using Content.Shared.Damage.Systems;
using Content.Shared.FixedPoint;
using Content.Shared.Mobs.Components;

namespace Content.Shared.Mobs.Systems;

public sealed partial class MobThresholdSystem
{
    [Dependency] private readonly DamageableSystem _traumaDamageable = default!;

    /// <summary>
    /// Trauma-compat: carries a body's damage over to another body (a polymorphed one, for example),
    /// scaled by how much punishment each of them can take before dying.
    /// </summary>
    public void TransferDamage(EntityUid target1, EntityUid target2)
    {
        if (!TryComp<DamageableComponent>(target1, out var oldDamage) ||
            !TryComp<DamageableComponent>(target2, out var newDamage) ||
            oldDamage.TotalDamage <= FixedPoint2.Zero)
        {
            return;
        }

        var scale = FixedPoint2.New(1);

        if (TryGetThresholdForState(target1, MobState.Dead, out var oldThreshold) &&
            TryGetThresholdForState(target2, MobState.Dead, out var newThreshold) &&
            oldThreshold > FixedPoint2.Zero)
        {
            scale = newThreshold.Value / oldThreshold.Value;
        }

        _traumaDamageable.SetDamage((target2, newDamage), oldDamage.Damage * scale);
    }
}
