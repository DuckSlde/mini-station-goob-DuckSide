// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Atmos.Components;

namespace Content.Server.Atmos.EntitySystems;

public sealed partial class FlammableSystem
{
    /// <summary>
    /// Trauma-compat: extinguishes the entity if it is on fire and can be extinguished.
    /// </summary>
    /// <returns>Whether the entity was extinguished.</returns>
    public bool TryExtinguish(Entity<FlammableComponent?> ent)
    {
        if (!Resolve(ent, ref ent.Comp, false) || !ent.Comp.OnFire || !ent.Comp.CanExtinguish)
            return false;

        Extinguish(ent.Owner, ent.Comp);
        return true;
    }
}
