// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Shared._Trauma.ComplexEffects.Effects;
using Content.Server.Polymorph.Systems;
using Content.Shared.Polymorph;

namespace Content.Goobstation.Server._Trauma.ComplexEffects;

/// <summary>
/// Server part of <see cref="ComplexEffectsSystem"/>: polymorphs only exist on the server in this codebase.
/// </summary>
public sealed partial class ServerComplexEffectsSystem : ComplexEffectsSystem
{
    [Dependency] private PolymorphSystem _polymorph = default!;

    protected override EntityUid? TryPolymorph(EntityUid uid, ProtoId<PolymorphPrototype> proto)
    {
        return _polymorph.PolymorphEntity(uid, proto);
    }
}
