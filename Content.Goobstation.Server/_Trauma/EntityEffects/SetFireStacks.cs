// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Server.Atmos.EntitySystems;
using Content.Shared.Atmos.Components;
using Content.Shared.EntityEffects;
using Content.Shared._Trauma.EntityEffects;
namespace Content.Goobstation.Server._Trauma.EntityEffects;

public sealed partial class FlammableEntityEffectSystem : EntityEffectSystem<FlammableComponent, SetFireStacks>
{
    [Dependency] private FlammableSystem _flammable = default!;

    protected override void Effect(Entity<FlammableComponent> entity, ref EntityEffectEvent<SetFireStacks> args)
    {
        var clamped = Math.Clamp(entity.Comp.FireStacks, args.Effect.Min ?? entity.Comp.MinimumFireStacks, args.Effect.Max ?? entity.Comp.MaximumFireStacks);
        _flammable.SetFireStacks(entity, clamped, entity.Comp, fireProtectionPenetration: args.Effect.FireProtectionPenetration);
    }
}
