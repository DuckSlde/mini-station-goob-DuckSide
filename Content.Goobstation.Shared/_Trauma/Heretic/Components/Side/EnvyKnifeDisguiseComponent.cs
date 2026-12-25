// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Actions;
using Content.Shared.Humanoid;

namespace Content.Goobstation.Shared._Trauma.Heretic.Components.Side;

/// <summary>
/// Set on a heretic while they wear the look of someone they stabbed with the envy's knife.
/// Holds what is needed to change them back.
/// </summary>
[RegisterComponent]
public sealed partial class EnvyKnifeDisguiseComponent : Component
{
    /// <summary>
    /// The action that drops the disguise.
    /// </summary>
    [DataField]
    public EntityUid? RevertAction;

    [DataField]
    public string? OriginalName;

    [DataField]
    public HumanoidAppearanceSnapshot? OriginalAppearance;
}

/// <summary>
/// Raised by the disguise's revert action.
/// </summary>
public sealed partial class DisguiseRevertEvent : InstantActionEvent
{
    [DataField]
    public bool RaiseRenameEvents;
}
