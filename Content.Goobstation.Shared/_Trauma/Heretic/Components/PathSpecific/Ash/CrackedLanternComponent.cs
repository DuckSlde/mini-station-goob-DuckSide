// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Shared._Trauma.Heretic.Systems.PathSpecific.Ash;
namespace Content.Goobstation.Shared._Trauma.Heretic.Components.PathSpecific.Ash;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class CrackedLanternComponent : Component
{
    [DataField, AutoNetworkedField]
    public EntityUid? Summoned;

    [DataField]
    public EntProtoId<CrackedLanternSummonComponent> SummonProto = "LanternHereticSummon";
}
