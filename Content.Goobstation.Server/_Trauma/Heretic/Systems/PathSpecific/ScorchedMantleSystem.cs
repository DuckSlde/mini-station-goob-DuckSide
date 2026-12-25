// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Server.Atmos.EntitySystems;
using Content.Goobstation.Shared._Trauma.Heretic.Systems.PathSpecific.Ash;
namespace Content.Goobstation.Server._Trauma.Heretic.Systems.PathSpecific;

public sealed partial class ScorchedMantleSystem : SharedScorchedMantleSystem
{
    [Dependency] private FlammableSystem _flammable = default!;

    protected override void UpdateFirestacks(EntityUid uid)
    {
        base.UpdateFirestacks(uid);

        _flammable.SetFireStacks(uid, 0.1f, ignite: true);
    }
}
