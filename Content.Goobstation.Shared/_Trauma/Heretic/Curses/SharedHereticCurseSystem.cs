// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Damage;
using Content.Shared.Damage.Systems;
using Content.Shared.StatusEffectNew;
using Content.Goobstation.Common.Traits;
using Content.Goobstation.Shared._Trauma.Heretic.Curses.Components;
using Robust.Shared.Timing;
namespace Content.Goobstation.Shared._Trauma.Heretic.Curses;

using DnaDict = Dictionary<string, (float, HashSet<EntityUid>)>;

public abstract partial class SharedHereticCurseSystem : EntitySystem
{
    [Dependency] protected IGameTiming Timing = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<CurseOfParalysisStatusEffectComponent, StatusEffectAppliedEvent>(OnParalysisApply);
        SubscribeLocalEvent<CurseOfParalysisStatusEffectComponent, StatusEffectRemovedEvent>(OnParalysisRemove);

        SubscribeLocalEvent<FragileCurseComponent, DamageModifyEvent>(OnModify);
    }

    private void OnModify(Entity<FragileCurseComponent> ent, ref DamageModifyEvent args)
    {
        if (!args.Damage.AnyPositive())
            return;

        args.Damage = DamageSpecifier.ApplyModifierSet(args.Damage, ent.Comp.ModifierSet);
    }

    private void OnParalysisApply(Entity<CurseOfParalysisStatusEffectComponent> ent, ref StatusEffectAppliedEvent args)
    {
        if (HasComp<LegsParalyzedComponent>(args.Target))
        {
            ent.Comp.WasParalyzed = true;
            return;
        }

        AddComp(args.Target, new LegsParalyzedComponent(), true);
    }

    private void OnParalysisRemove(Entity<CurseOfParalysisStatusEffectComponent> ent, ref StatusEffectRemovedEvent args)
    {
        if (Timing.ApplyingState || ent.Comp.WasParalyzed)
            return;

        if (TerminatingOrDeleted(args.Target))
            return;

        RemCompDeferred<LegsParalyzedComponent>(args.Target);
    }

    public virtual void CurseCrewmember(Entity<HereticCurseProviderComponent> provider,
        EntityUid rune,
        EntityUid user,
        bool popup,
        DnaDict? dnaDict = null)
    {
    }
}
