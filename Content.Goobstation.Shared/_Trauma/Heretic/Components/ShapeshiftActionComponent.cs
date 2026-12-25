// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Polymorph;
namespace Content.Goobstation.Shared._Trauma.Heretic.Components;

[RegisterComponent, NetworkedComponent]
public sealed partial class ShapeshiftActionComponent : Component
{
    [DataField(required: true)]
    public List<ProtoId<PolymorphPrototype>> Polymorphs = new();

    [DataField]
    public LocId Speech = "heretic-speech-shapeshft";
}
