// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Temperature.Components;
using Robust.Shared.Map;

namespace Content.Shared.Temperature.Systems;

public abstract partial class SharedTemperatureSystem
{
    /// <summary>
    /// Trauma-compat: sets the temperature outright and lets everyone know it changed.
    /// </summary>
    public void SetTemperature(Entity<TemperatureComponent?> entity, float temp)
    {
        if (!TemperatureQuery.Resolve(entity, ref entity.Comp))
            return;

        var lastTemp = entity.Comp.CurrentTemperature;
        entity.Comp.CurrentTemperature = temp;
        var changeEv = new OnTemperatureChangeEvent(entity.Comp.CurrentTemperature, lastTemp, temp - lastTemp);
        RaiseLocalEvent(entity, changeEv, broadcast: true);
    }
}
