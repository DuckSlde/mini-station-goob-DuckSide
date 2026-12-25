// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Shared._Trauma.Heretic.Components;
using Content.Goobstation.Shared._Trauma.Heretic.Events;
namespace Content.Goobstation.Server._Trauma.Heretic.Abilities;

public sealed partial class HereticAbilitySystem
{
    [SubscribeLocalEvent]
    private void OnDraftsModify(Entity<HereticComponent> ent, ref HereticModifySideKnowledgeDraftsEvent args)
    {
        foreach (var (key, value) in args.SideKnowledgeDrafts)
        {
            if (ent.Comp.SideKnowledgeDrafts.TryGetValue(key, out var existing))
                ent.Comp.SideKnowledgeDrafts[key] = Math.Max(0, existing + value);
            else
                ent.Comp.SideKnowledgeDrafts.Add(key, Math.Max(0, value));
        }
    }
}
