using Content.Goobstation.Server._Trauma.Heretic.Systems;
using Content.Goobstation.Shared._Trauma.Heretic.Components;
using Content.Goobstation.Shared._Trauma.Heretic.Events;
using Content.Shared.Mind;

namespace Content.Goobstation.Server.Achievements.Conditions;

public sealed partial class HereticAscensionCondition : AchievementCondition
{
    [DataField]
    public HereticPath? Path;
}

public sealed class HereticAscensionConditionSystem : AchievementConditionSystem<HereticAscensionCondition>
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<MindComponent, EventHereticAscension>(OnAscension, after: [typeof(HereticSystem)]);
    }

    private void OnAscension(Entity<MindComponent> ent, ref EventHereticAscension args)
    {
        if (ent.Comp.CurrentEntity is not { } body
            || !TryComp<HereticComponent>(ent, out var heretic)
            || !heretic.Ascended)
            return;

        foreach (var (proto, condition) in Entries)
        {
            if (condition.Path == null || condition.Path == heretic.CurrentPath)
                Achievements.AddProgress(body, proto);
        }
    }
}
