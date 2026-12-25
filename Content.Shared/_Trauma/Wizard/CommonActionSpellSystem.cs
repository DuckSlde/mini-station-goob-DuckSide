// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Shared._Trauma.Wizard;

public sealed partial class CommonActionSpellSystem : EntitySystem
{
    public event Action? StopTargeting;

    public void DoStopTargeting()
    {
        StopTargeting?.Invoke();
    }
}
