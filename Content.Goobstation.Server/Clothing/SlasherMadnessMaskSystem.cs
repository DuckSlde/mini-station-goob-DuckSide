// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Common.Flammability;
using Content.Goobstation.Shared._Trauma.Heretic.Systems;
using Content.Goobstation.Shared.Clothing.Components;
using Content.Shared.Atmos;
using Content.Shared.Clothing.Components;
using Content.Shared.Damage.Components;
using Content.Shared.Damage.Systems;
using Content.Shared.Inventory;
using Content.Shared.Inventory.Events;
using Content.Shared.Jittering;
using Content.Shared.StatusEffectNew;
using Content.Shared.Temperature;
using Robust.Shared.Random;

namespace Content.Goobstation.Server.Clothing;

/// <summary>
/// Mini-station: handles the Slasher cult kit madness mask.
/// Heretics use the Trauma version of the mask instead.
/// </summary>
public sealed partial class SlasherMadnessMaskSystem : EntitySystem
{
    [Dependency] private EntityLookupSystem _lookup = default!;
    [Dependency] private SharedStaminaSystem _stamina = default!;
    [Dependency] private SharedJitteringSystem _jitter = default!;
    [Dependency] private StatusEffectsSystem _statusEffect = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private SharedHereticSystem _heretic = default!;
    [Dependency] private InventorySystem _inventory = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<SlasherMadnessMaskComponent, BeingUnequippedAttemptEvent>(OnUnequip);
        SubscribeLocalEvent<SlasherMadnessMaskComponent, InventoryRelayedEvent<GetFireProtectionEvent>>(OnGetProtection);
        SubscribeLocalEvent<SlasherMadnessMaskComponent, InventoryRelayedEvent<ModifyChangedTemperatureEvent>>(
            OnTemperatureChangeAttempt);
    }

    private void OnUnequip(Entity<SlasherMadnessMaskComponent> ent, ref BeingUnequippedAttemptEvent args)
    {
        if (_heretic.IsHereticOrGhoul(args.Unequipee))
            return;

        if (TryComp<ClothingComponent>(ent, out var clothing) && (clothing.Slots & args.SlotFlags) == SlotFlags.NONE)
            return;

        args.Cancel();
    }

    private void OnTemperatureChangeAttempt(Entity<SlasherMadnessMaskComponent> ent,
        ref InventoryRelayedEvent<ModifyChangedTemperatureEvent> args)
    {
        if (!_heretic.IsHereticOrGhoul(args.Args.Target))
            return;

        if (args.Args.TemperatureDelta > 0)
            args.Args.TemperatureDelta = 0;
    }

    private void OnGetProtection(Entity<SlasherMadnessMaskComponent> ent, ref InventoryRelayedEvent<GetFireProtectionEvent> args)
    {
        if (!_heretic.IsHereticOrGhoul(args.Args.Target) || HasComp<VeryFlammableComponent>(args.Args.Target))
            return;

        args.Args.Multiplier = -10f; // Basically ignore fire AP
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<SlasherMadnessMaskComponent, ClothingComponent>();
        while (query.MoveNext(out var uid, out var mask, out var clothing))
        {
            if (clothing.InSlot == null)
                continue;

            mask.UpdateAccumulator += frameTime;

            if (mask.UpdateAccumulator < mask.UpdateTimer)
                continue;

            mask.UpdateAccumulator = 0;

            var lookup = _lookup.GetEntitiesInRange(uid, 5f);
            foreach (var look in lookup)
            {
                // heathens exclusive
                if (_heretic.IsHereticOrGhoul(look))
                    continue;

                if (!mask.AffectWearer
                    && _inventory.TryGetContainingEntity(uid, out var wearer)
                    && look == wearer)
                    continue;

                if (HasComp<StaminaComponent>(look) && _random.Prob(mask.StaminaProb))
                    _stamina.TakeOvertimeStaminaDamage(look, mask.StaminaDamage);

                if (_random.Prob(mask.JitterProb))
                    _jitter.DoJitter(look, TimeSpan.FromSeconds(.5f), true, amplitude: 5, frequency: 10);

                if (_random.Prob(mask.RainbowProb))
                {
                    _statusEffect.TryAddStatusEffectDuration(look,
                        "StatusEffectSeeingRainbow",
                        out _,
                        mask.RainbowDuration);
                }
            }
        }
    }
}
