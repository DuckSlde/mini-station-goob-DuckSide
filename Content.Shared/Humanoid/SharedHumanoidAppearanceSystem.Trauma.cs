// SPDX-License-Identifier: AGPL-3.0-or-later

using System;
using Content.Shared.Humanoid.Markings;
using Content.Shared.Humanoid.Prototypes;
using Robust.Shared.Enums;
using Robust.Shared.GameObjects.Components.Localization;
using Robust.Shared.Prototypes;

namespace Content.Shared.Humanoid;

/// <summary>
/// A copy of a humanoid's appearance, taken with
/// <see cref="SharedHumanoidAppearanceSystem.CaptureAppearance"/>.
/// </summary>
[DataDefinition]
public sealed partial class HumanoidAppearanceSnapshot
{
    [DataField]
    public ProtoId<SpeciesPrototype> Species = "Human";

    [DataField]
    public Color SkinColor;

    [DataField]
    public Color EyeColor;

    [DataField]
    public int Age;

    [DataField]
    public float Height = 1f;

    [DataField]
    public float Width = 1f;

    [DataField]
    public Sex Sex;

    [DataField]
    public Gender Gender;

    [DataField]
    public Dictionary<HumanoidVisualLayers, CustomBaseLayerInfo> CustomBaseLayers = new();

    [DataField]
    public MarkingSet MarkingSet = new();
}

public abstract partial class SharedHumanoidAppearanceSystem
{
    /// <summary>
    ///     Sets the eye color of this humanoid mob. The eyes are one of the species' default markings,
    ///     so every default marking is recolored to match.
    /// </summary>
    /// <param name="uid">The humanoid mob's UID.</param>
    /// <param name="color">Eye color to set on the humanoid mob.</param>
    /// <param name="sync">Whether to synchronize this to the humanoid mob, or not.</param>
    /// <param name="humanoid">Humanoid component of the entity</param>
    public void SetEyeColor(EntityUid uid, Color color, bool sync = true, HumanoidAppearanceComponent? humanoid = null)
    {
        if (!Resolve(uid, ref humanoid) || humanoid.EyeColor == color)
            return;

        humanoid.EyeColor = color;

        foreach (var (category, points) in humanoid.MarkingSet.Points)
        {
            if (!humanoid.MarkingSet.Markings.TryGetValue(category, out var markings))
                continue;

            foreach (var marking in markings)
            {
                if (!points.DefaultMarkings.Contains(new ProtoId<MarkingPrototype>(marking.MarkingId)) ||
                    !_markingManager.Markings.TryGetValue(marking.MarkingId, out var prototype))
                {
                    continue;
                }

                var colors = MarkingColoring.GetMarkingLayerColors(prototype,
                    humanoid.SkinColor,
                    humanoid.EyeColor,
                    humanoid.MarkingSet);

                for (var i = 0; i < marking.MarkingColors.Count && i < colors.Count; i++)
                    marking.SetColor(i, colors[i]);
            }
        }

        if (sync)
        {
            Dirty(uid, humanoid);
            RaiseMarkingsChanged(uid);
        }
    }

    /// <summary>
    ///     Takes a copy of a humanoid's appearance that <see cref="RestoreAppearance"/> can put back later.
    /// </summary>
    /// <param name="uid">The humanoid mob's UID.</param>
    /// <param name="humanoid">Humanoid component of the entity</param>
    public HumanoidAppearanceSnapshot? CaptureAppearance(EntityUid uid, HumanoidAppearanceComponent? humanoid = null)
    {
        if (!Resolve(uid, ref humanoid, false))
            return null;

        return new HumanoidAppearanceSnapshot
        {
            Species = humanoid.Species,
            SkinColor = humanoid.SkinColor,
            EyeColor = humanoid.EyeColor,
            Age = humanoid.Age,
            Height = humanoid.Height,
            Width = humanoid.Width,
            Sex = humanoid.Sex,
            Gender = humanoid.Gender,
            CustomBaseLayers = new(humanoid.CustomBaseLayers),
            MarkingSet = new MarkingSet(humanoid.MarkingSet),
        };
    }

    /// <summary>
    ///     Puts a previously captured appearance back onto the humanoid mob it was taken from.
    /// </summary>
    /// <param name="uid">The humanoid mob's UID.</param>
    /// <param name="appearance">The appearance to restore.</param>
    /// <param name="sync">Whether to synchronize this to the humanoid mob, or not.</param>
    /// <param name="humanoid">Humanoid component of the entity</param>
    public void RestoreAppearance(EntityUid uid,
        HumanoidAppearanceSnapshot appearance,
        bool sync = true,
        HumanoidAppearanceComponent? humanoid = null)
    {
        if (!Resolve(uid, ref humanoid, false))
            return;

        humanoid.Species = appearance.Species;
        SetSkinColor(uid, appearance.SkinColor, false, false, humanoid);
        humanoid.EyeColor = appearance.EyeColor;
        humanoid.Age = appearance.Age;
        humanoid.Height = appearance.Height;
        humanoid.Width = appearance.Width;
        SetSex(uid, appearance.Sex, false, humanoid);
        humanoid.CustomBaseLayers = new(appearance.CustomBaseLayers);
        humanoid.MarkingSet = new MarkingSet(appearance.MarkingSet);
        humanoid.Gender = appearance.Gender;

        if (TryComp<GrammarComponent>(uid, out var grammar))
            _grammarSystem.SetGender((uid, grammar), appearance.Gender);

        _identity.QueueIdentityUpdate(uid);

        if (sync)
        {
            Dirty(uid, humanoid);
            RaiseMarkingsChanged(uid);
        }
    }
}
