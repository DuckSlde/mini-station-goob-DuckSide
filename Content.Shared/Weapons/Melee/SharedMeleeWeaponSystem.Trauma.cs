// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Common.Weapons;
using Robust.Shared.Map;

namespace Content.Shared.Weapons.Melee;

public abstract partial class SharedMeleeWeaponSystem
{
    /// <summary>
    /// Trauma: lets other systems (e.g. tailed entities) override melee range checks.
    /// Returns true if the event was handled.
    /// </summary>
    protected bool RaiseInRangeEvent(EntityUid ent,
        EntityUid target,
        float range,
        EntityCoordinates? targetCoordinates,
        Angle? targetAngle,
        out bool inRange)
    {
        var ev = new MeleeInRangeEvent(ent, target, range, targetCoordinates, targetAngle);
        RaiseLocalEvent(ent, ref ev);
        inRange = ev.InRange;
        return ev.Handled;
    }
}
