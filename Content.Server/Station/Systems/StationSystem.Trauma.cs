// SPDX-License-Identifier: AGPL-3.0-or-later

using System.Diagnostics.CodeAnalysis;
using Content.Server.Atmos.Components;
using Content.Shared.Maps;
using Content.Shared.Station.Components;
using Robust.Shared.Collections;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Random;

namespace Content.Server.Station.Systems;

public sealed partial class StationSystem
{
    [Dependency] private readonly IRobustRandom _traumaRandom = default!;
    [Dependency] private readonly SharedMapSystem _traumaMap = default!;
    [Dependency] private readonly TurfSystem _traumaTurf = default!;
    [Dependency] private readonly Content.Server.Atmos.EntitySystems.AtmosphereSystem _traumaAtmos = default!;

    /// <summary>
    /// Trauma-compat: picks a random station.
    /// </summary>
    public bool TryGetRandomStation([NotNullWhen(true)] out Entity<StationDataComponent>? station, Func<EntityUid, bool>? filter = null)
    {
        var stations = new ValueList<Entity<StationDataComponent>>();

        filter ??= _ => true;
        var query = AllEntityQuery<StationDataComponent>();

        while (query.MoveNext(out var uid, out var data))
        {
            if (filter(uid))
                stations.Add((uid, data));
        }

        if (stations.Count == 0)
        {
            station = null;
            return false;
        }

        station = stations[_traumaRandom.Next(stations.Count)];
        return true;
    }

    /// <summary>
    /// Trauma-compat: the grid a station is mainly on. Stations here keep their grids in no particular order,
    /// so the largest one is taken.
    /// </summary>
    public Entity<MapGridComponent>? GetStationMainGrid(Entity<StationDataComponent> station)
    {
        if (GetLargestGrid(station.AsNullable()) is not { } grid ||
            !TryComp(grid, out MapGridComponent? gridComp))
        {
            return null;
        }

        return (grid, gridComp);
    }

    /// <summary>
    /// Trauma-compat: looks for a random non-space, non-blocked tile on the grid.
    /// </summary>
    public bool TryFindTileOnGrid(Entity<MapGridComponent> grid,
        out Vector2i tile,
        out EntityCoordinates targetCoords,
        int tries = 10)
    {
        tile = default;
        targetCoords = EntityCoordinates.Invalid;

        var aabb = grid.Comp.LocalAABB;

        for (var i = 0; i < tries; i++)
        {
            var randomX = _traumaRandom.Next((int) aabb.Left, (int) aabb.Right);
            var randomY = _traumaRandom.Next((int) aabb.Bottom, (int) aabb.Top);

            tile = new Vector2i(randomX, randomY);

            if (!_traumaMap.TryGetTile(grid.Comp, tile, out var selectedTile) || selectedTile.IsEmpty ||
                _traumaTurf.IsSpace(selectedTile))
            {
                continue;
            }

            var map = Transform(grid.Owner).MapUid;
            Entity<MapAtmosphereComponent?>? mapEnt = map is { } mapUid
                ? (mapUid, CompOrNull<MapAtmosphereComponent>(mapUid))
                : null;

            if (_traumaAtmos.IsTileSpace((grid.Owner, CompOrNull<GridAtmosphereComponent>(grid.Owner)), mapEnt, tile) ||
                _traumaAtmos.IsTileAirBlockedCached((grid.Owner, CompOrNull<GridAtmosphereComponent>(grid.Owner)), tile))
            {
                continue;
            }

            targetCoords = _traumaMap.GridTileToLocal(grid.Owner, grid.Comp, tile);
            return true;
        }

        return false;
    }
}
