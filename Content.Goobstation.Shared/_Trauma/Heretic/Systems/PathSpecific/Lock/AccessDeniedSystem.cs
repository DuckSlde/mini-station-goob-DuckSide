// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.StatusEffectNew;
using Content.Shared.StatusEffectNew.Components;
using Content.Shared._Trauma.Heretic;
using Content.Goobstation.Shared._Trauma.Heretic.Components.StatusEffects;
namespace Content.Goobstation.Shared._Trauma.Heretic.Systems.PathSpecific.Lock;

public sealed partial class AccessDeniedSystem : EntitySystem
{
    [Dependency] private StatusEffectsSystem _status = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<StatusEffectContainerComponent, BeforeAccessReaderCheckEvent>(OnBeforeCheck);
    }

    private void OnBeforeCheck(Entity<StatusEffectContainerComponent> ent, ref BeforeAccessReaderCheckEvent args)
    {
        if (_status.HasEffectComp<AccessDeniedStatusEffectComponent>(ent))
            args.Cancelled = true;
    }
}
