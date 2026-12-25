// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared._Trauma.Actions;

namespace Content.Shared.Actions;

public abstract partial class SharedActionsSystem
{
    /// <summary>
    /// Targeted actions skip their validation when they shouldn't be targeted,
    /// for example an action that is both instant and targeted depending on a condition.
    /// </summary>
    private bool ShouldValidateTargetAction(EntityUid action)
    {
        var ev = new ActionShouldTargetEvent(true);
        RaiseLocalEvent(action, ref ev);
        return ev.ShouldTarget;
    }
}
