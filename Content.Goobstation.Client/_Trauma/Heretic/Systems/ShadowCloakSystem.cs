// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Client._Trauma.Heretic.SpriteOverlay;
using Content.Shared._Trauma.Sprite;
using Content.Goobstation.Shared._Trauma.Heretic.Components;
using Content.Goobstation.Shared._Trauma.Heretic.Components.PathSpecific.Ash;
using Content.Goobstation.Shared._Trauma.Heretic.Components.PathSpecific.Blade;
using Content.Goobstation.Shared._Trauma.Heretic.Components.PathSpecific.Cosmos;
using Content.Goobstation.Shared._Trauma.Heretic.Components.PathSpecific.Rust;
using Content.Goobstation.Shared._Trauma.Heretic.Components.PathSpecific.Void;
using Content.Goobstation.Shared._Trauma.Heretic.Components.Side;
using Content.Goobstation.Shared._Trauma.Heretic.Systems.Side;
using Content.Shared._Goobstation.Wizard.Traps;
using Content.Shared._Trauma.Heretic.Components;
namespace Content.Goobstation.Client._Trauma.Heretic.Systems;

public sealed partial class ShadowCloakSystem : SharedShadowCloakSystem
{
    [Dependency] private AppearanceSystem _appearance = default!;
    [Dependency] private SpriteSystem _sprite = default!;
    [Dependency] private CommonSpriteVisibilitySystem _spriteVis = default!;
    [Dependency] private EntityQuery<SpriteComponent> _spriteQuery = default!;

    private TimeSpan _nextUpdate;

    private static readonly TimeSpan UpdateDelay = TimeSpan.FromSeconds(1);

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ShadowCloakedComponent, SpriteOverlayUpdatedEvent<EntropicPlumeAffectedComponent>>(UpdateOverlay);
        SubscribeLocalEvent<ShadowCloakedComponent, SpriteOverlayUpdatedEvent<FireBlastedComponent>>(UpdateOverlay);
        SubscribeLocalEvent<ShadowCloakedComponent, SpriteOverlayUpdatedEvent<HereticCombatMarkComponent>>(UpdateOverlay);
        SubscribeLocalEvent<ShadowCloakedComponent, SpriteOverlayUpdatedEvent<HereticEyeOverlayComponent>>(UpdateOverlay);
        SubscribeLocalEvent<ShadowCloakedComponent, SpriteOverlayUpdatedEvent<IceCubeComponent>>(UpdateOverlay);
        SubscribeLocalEvent<ShadowCloakedComponent, SpriteOverlayUpdatedEvent<SacramentsOfPowerComponent>>(UpdateOverlay);
        SubscribeLocalEvent<ShadowCloakedComponent, SpriteOverlayUpdatedEvent<StarMarkComponent>>(UpdateOverlay);
        SubscribeLocalEvent<ShadowCloakedComponent, SpriteOverlayUpdatedEvent<VoidCurseComponent>>(UpdateOverlay);
        SubscribeLocalEvent<ShadowCloakedComponent, SpriteOverlayUpdatedEvent<HereticArenaParticipantComponent>>(UpdateOverlay);
        SubscribeLocalEvent<ShadowCloakedComponent, SpriteOverlayUpdatedEvent<AimedRifleMarkerComponent>>(UpdateOverlay);
        SubscribeLocalEvent<ShadowCloakedComponent, SpriteOverlayUpdatedEvent<UnfathomableCurioShieldComponent>>(UpdateOverlay);

        UpdatesOutsidePrediction = true;
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var now = Timing.CurTime;

        if (now < _nextUpdate)
            return;

        _nextUpdate = now + UpdateDelay;

        // Sync post shaders user -> cloak
        var query = EntityQueryEnumerator<ShadowCloakEntityComponent, SpriteComponent>();
        while (query.MoveNext(out var uid, out var cloak, out var sprite))
        {
            if (cloak.User is not { } user || !Exists(user) || !_spriteQuery.TryComp(user, out var userSprite))
                continue;

            foreach (var shader in cloak.ShadersToCopy)
            {
                if (!_sprite.TryGetPostShader((user, userSprite), shader, out var entry))
                {
                    _sprite.RemovePostShader((uid, sprite), shader);
                    continue;
                }

                if (_sprite.HasPostShader((uid, sprite), shader))
                    continue;

                // Don't raise shader event cause it is already being raised on user and shader instance is the same
                var args = new SpriteComponent.PostShaderArgs(shader, entry.Shader)
                {
                    Before = entry.Before,
                    After = entry.After,
                };

                _sprite.SetPostShader((uid, sprite), args);
            }
        }
    }

    [SubscribeLocalEvent]
    private void OnEntityStartup(Entity<ShadowCloakEntityComponent> ent, ref ComponentStartup args)
    {
        if (!Exists(ent.Comp.User))
            return;

        // Update visual appearance
        if (TryComp(ent.Comp.User.Value, out SpriteComponent? sprite))
            _appearance.OnChangeData(ent.Comp.User.Value, sprite);
    }

    private void UpdateOverlay<T>(Entity<ShadowCloakedComponent> ent, ref SpriteOverlayUpdatedEvent<T> args)
        where T : BaseSpriteOverlayComponent
    {
        if (GetShadowCloakEntity(ent) is not { } cloak)
            return;

        if (args.Added)
            args.Sys.AddOverlay(cloak.Owner, args.Comp, ent);
        else
            args.Sys.RemoveOverlay(cloak.Owner, args.Comp);
    }

    protected override void Startup(Entity<ShadowCloakedComponent> ent)
    {
        base.Startup(ent);

        _spriteVis.UpdateVisibilityModifiers(ent, nameof(ShadowCloakedComponent), 0f);
    }

    protected override void Shutdown(Entity<ShadowCloakedComponent> ent)
    {
        base.Shutdown(ent);

        _spriteVis.UpdateVisibilityModifiers(ent, nameof(ShadowCloakedComponent), 1f);
    }
}
