// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Shared.Item.ItemToggle.Components;

// Trauma-Station port: lets an item swap components instead of only adding them on activation.
public sealed partial class ComponentTogglerComponent
{
    /// <summary>
    /// Components removed from the target on activation and added back on deactivation.
    /// </summary>
    [DataField]
    public ComponentRegistry DeactivateComponents = new();
}
