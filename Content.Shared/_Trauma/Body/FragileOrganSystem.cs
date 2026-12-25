// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared._Trauma.Body.Components;
using Content.Shared._Trauma.Compat;
using Content.Shared.Body.Events;
using Content.Shared.Gibbing.Systems;

namespace Content.Shared._Trauma.Body;

public sealed partial class FragileOrganSystem : EntitySystem
{
    [Dependency] private GibbingSystem _gibbing = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<FragileOrganComponent, OrganRemovedEvent>(OnRemove);
    }

    private void OnRemove(Entity<FragileOrganComponent> ent, ref OrganRemovedEvent args)
    {
        if (TerminatingOrDeleted(ent))
            return;

        _gibbing.Gib(ent.Owner);
    }
}
