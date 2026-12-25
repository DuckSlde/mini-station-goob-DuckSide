// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Weather;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Shared.Weather;

public abstract partial class SharedWeatherSystem
{
    /// <summary>
    /// Trauma-compat: weather is a prototype here instead of a status effect entity,
    /// so the entity id is looked up as a <see cref="WeatherPrototype"/> id.
    /// Ends every other weather on the map first.
    /// </summary>
    public bool TrySetWeather(MapId mapId, EntProtoId weatherProto, out EntityUid? weatherEnt, TimeSpan? duration = null)
    {
        weatherEnt = null;
        if (!ProtoMan.TryIndex(weatherProto.Id, out WeatherPrototype? proto) ||
            !_mapSystem.TryGetMap(mapId, out var mapUid))
        {
            return false;
        }

        SetWeather(mapId, proto, duration is { } left ? Timing.CurTime + left : null);
        weatherEnt = mapUid;
        return true;
    }

    /// <summary>
    /// Trauma-compat: the weather on the map slowly goes away, gone after <see cref="WeatherComponent.ShutdownTime"/>.
    /// </summary>
    public bool TryRemoveWeather(EntityUid mapUid, EntProtoId weatherProto)
    {
        if (!ProtoMan.TryIndex(weatherProto.Id, out WeatherPrototype? proto) ||
            !TryComp<WeatherComponent>(mapUid, out var comp) ||
            !comp.Weather.TryGetValue(proto.ID, out var weather))
        {
            return false;
        }

        var end = Timing.CurTime + WeatherComponent.ShutdownTime;
        if (weather.EndTime != null && weather.EndTime <= end)
            return false;

        weather.EndTime = end;
        Dirty(mapUid, comp);
        return true;
    }
}
