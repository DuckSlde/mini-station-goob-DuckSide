// SPDX-License-Identifier: AGPL-3.0-or-later

using System.Linq;
using Content.Shared.Body.Components;
using Content.Shared.Body.Organ;

namespace Content.Shared.Body.Systems;

public abstract partial class SharedBodySystem
{
    /// <summary>
    /// Trauma-compat helper: everything attached to the body that has a <typeparamref name="T"/>.
    /// Trauma counts the limbs among the organs, so body parts are looked at as well as the organs proper.
    /// </summary>
    public List<Entity<T>> GetOrgans<T>(Entity<BodyComponent?> body) where T : IComponent
    {
        var query = GetEntityQuery<T>();
        var list = new List<Entity<T>>();

        if (!Resolve(body, ref body.Comp, false))
            return list;

        foreach (var part in GetBodyChildren(body.Owner, body.Comp))
        {
            if (query.TryGetComponent(part.Id, out var partComp))
                list.Add(new Entity<T>(part.Id, partComp));
        }

        foreach (var organ in GetBodyOrganEntityComps<T>(body))
            list.Add(new Entity<T>(organ.Owner, organ.Comp1));

        return list;
    }

    /// <summary>
    /// Trauma-compat helper: every organ of the body.
    /// </summary>
    public List<Entity<OrganComponent>> GetOrgans(Entity<BodyComponent?> body)
    {
        return GetOrgans<OrganComponent>(body);
    }
}
