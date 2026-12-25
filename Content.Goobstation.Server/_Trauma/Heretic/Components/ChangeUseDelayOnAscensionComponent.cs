// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Shared._Trauma.Heretic.Components;
namespace Content.Goobstation.Server._Trauma.Heretic.Components;

[RegisterComponent]
public sealed partial class ChangeUseDelayOnAscensionComponent : Component
{
    [DataField(required: true)]
    public TimeSpan NewUseDelay;

    [DataField]
    public HereticPath? RequiredPath;
}
