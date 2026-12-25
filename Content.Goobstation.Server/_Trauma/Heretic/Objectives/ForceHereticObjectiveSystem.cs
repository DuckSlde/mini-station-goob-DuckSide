// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Server.Administration.Logs;
using Content.Shared.Antag;
using Content.Shared.Database;
using Content.Shared.Objectives.Components;
using Content.Server.GameTicking.Rules.Components;
using Robust.Shared.Player;
using Content.Server.Antag;
namespace Content.Goobstation.Server._Trauma.Heretic.Objectives;

public sealed partial class ForceHereticObjectiveSystem : EntitySystem
{
    [Dependency] private AntagSelectionSystem _antag = default!;
    [Dependency] private IAdminLogManager _adminLog = default!;

    // our roundstart rule keeps the id used by the game presets of this fork (Trauma: HereticRoundstart)
    private static readonly EntProtoId HereticRule = "Heretic";

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ForceHereticObjectiveComponent, ObjectiveAfterAssignEvent>(OnAssigned);
    }

    private void OnAssigned(Entity<ForceHereticObjectiveComponent> ent, ref ObjectiveAfterAssignEvent args)
    {
        if (args.Mind.CurrentEntity is not {} uid ||
            !TryComp<ActorComponent>(uid, out var actor))
            return;

        _antag.ForceMakeAntag<HereticRuleComponent>(actor.PlayerSession, HereticRule);

        _adminLog.Add(LogType.Mind,
            LogImpact.High,
            $"{ToPrettyString(uid)} has been given heretic status by objective {ToPrettyString(ent)}");
    }
}
