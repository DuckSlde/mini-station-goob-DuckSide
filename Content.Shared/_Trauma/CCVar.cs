// SPDX-License-Identifier: AGPL-3.0-or-later

using Robust.Shared.Configuration;

namespace Content.Shared._Trauma;

/// <summary>
/// Trauma cvars, only the ones this codebase makes use of.
/// </summary>
[CVarDefs]
public sealed class TraumaCVars
{
    /// <summary>
    /// Special audio volume like fear sounds.
    /// </summary>
    public static readonly CVarDef<float> SpecialAudioVolume =
        CVarDef.Create("trauma.special_audio_volume", 1f, CVar.ARCHIVE | CVar.CLIENTONLY);
}
