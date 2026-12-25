// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Server.Atmos.Components;
using Content.Server.Atmos.EntitySystems;
using Content.Goobstation.Shared._Trauma.Heretic.Components.PathSpecific.Cosmos;
using Content.Goobstation.Shared._Trauma.Heretic.Systems.PathSpecific.Cosmos;
namespace Content.Goobstation.Server._Trauma.Heretic.Systems.PathSpecific;

public sealed partial class StarMarkSystem : SharedStarMarkSystem
{
    [Dependency] private AirtightSystem _airtight = default!;

    protected override void InitializeCosmicField(Entity<CosmicFieldComponent> field, int strength)
    {
        base.InitializeCosmicField(field, strength);

        if (strength < 2)
            return;

        var airtight = EnsureComp<AirtightComponent>(field);
        airtight.BlockExplosions = true;
        _airtight.UpdatePosition((field.Owner, airtight));
    }
}
