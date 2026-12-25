// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Goobstation.Shared.Clothing.Components;

/// <summary>
/// Mini-station: madness mask worn by the Slasher cult kit.
/// The heretic version of the mask is <see cref="Content.Goobstation.Shared._Trauma.Heretic.Components.Side.MadnessMaskComponent"/>.
/// </summary>
[RegisterComponent, AutoGenerateComponentState]
public sealed partial class SlasherMadnessMaskComponent : Component
{
    public float UpdateAccumulator = 0f;

    [DataField, AutoNetworkedField]
    public float UpdateTimer = 1f;

    [DataField, AutoNetworkedField]
    public bool AffectWearer = true;

    [DataField, AutoNetworkedField]
    public float StaminaProb = 0.4f;

    [DataField, AutoNetworkedField]
    public float JitterProb = 0.4f;

    [DataField, AutoNetworkedField]
    public float RainbowProb = 0.25f;

    [DataField, AutoNetworkedField]
    public float StaminaDamage = 10f;

    [DataField, AutoNetworkedField]
    public TimeSpan RainbowDuration = TimeSpan.FromSeconds(10f);
}
