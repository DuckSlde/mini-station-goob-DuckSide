// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Server.Store.Systems;
using Content.Shared.Store.Components;

namespace Content.Goobstation.Server._Trauma.Heretic.Abilities;

public sealed partial class HereticAbilitySystem
{
    [Dependency] private StoreSystem _storeUi = default!;

    /// <summary>
    /// Server half of the hook <see cref="SharedHereticAbilitySystem"/> left open: the store only exists on the server here.
    /// </summary>
    protected override void ToggleStoreUi(EntityUid user, Entity<StoreComponent> store)
    {
        _storeUi.ToggleUi(user, store, store);
    }
}
