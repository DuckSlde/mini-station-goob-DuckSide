// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.EntityEffects;
namespace Content.Shared._Trauma.EntityEffects;

/// <summary>
/// Clamps target fire stacks between Min and Max
/// </summary>
public sealed partial class SetFireStacks : EntityEffectBase<SetFireStacks>
{
    [DataField]
    public float? Min;

    [DataField]
    public float? Max;

    [DataField]
    public float FireProtectionPenetration;
}
