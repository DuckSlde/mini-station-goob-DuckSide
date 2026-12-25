// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.EntityEffects;
using Content.Goobstation.Shared._Trauma.Heretic.Components;
using Content.Goobstation.Shared._Trauma.Heretic.Events;
using Content.Goobstation.Shared._Trauma.Heretic.Rituals;
namespace Content.Goobstation.Shared._Trauma.Heretic.Prototypes;

[Prototype]
public sealed partial class HereticKnowledgePrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    [DataField]
    public HereticPath? Path;

    [DataField]
    public int Stage = 1;

    /// <summary>
    ///     Indicates that this should not be on a main branch.
    /// </summary>
    [DataField]
    public bool SideKnowledge;

    // TODO: kill
    /// <summary>
    ///     What knowledge event should be raised (on body)
    /// </summary>
    [DataField, NonSerialized]
    public HereticKnowledgeEvent? Event;

    [DataField]
    public EntityEffect[]? Effects;

    /// <summary>
    ///     What event should be raised (on mind)
    /// </summary>
    [DataField]
    public object? MindEvent;

    /// <summary>
    ///     What rituals should be given
    /// </summary>
    [DataField]
    public List<EntProtoId<HereticRitualComponent>>? RitualPrototypes;

    /// <summary>
    ///     What actions should be given
    /// </summary>
    [DataField]
    public List<EntProtoId>? ActionPrototypes;
}
