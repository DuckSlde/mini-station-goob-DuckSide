// SPDX-License-Identifier: AGPL-3.0-or-later

using Robust.Shared.Utility;

namespace Content.Goobstation.Common.Examine;

public sealed class ExamineCompletedEvent : EntityEventArgs
{
    public FormattedMessage Message { get; }
    public EntityUid Examined { get; }
    public EntityUid Examiner { get; }
    public bool IsSecondaryInfo { get; }

    public ExamineCompletedEvent(FormattedMessage message, EntityUid examined, EntityUid examiner, bool isSecondaryInfo = false)
    {
        Message = message;
        Examined = examined;
        Examiner = examiner;
        IsSecondaryInfo = isSecondaryInfo;
    }
}

/// <summary>
/// Raised directed on the examiner after an entity has been examined, can be used to change the resulting message.
/// </summary>
[ByRefEvent]
public record struct UserExaminedEvent(FormattedMessage Message, EntityUid Examined);

/// <summary>
/// Raised directed on the viewer to override the name of an entity in examine.
/// </summary>
[ByRefEvent]
public record struct GetExamineNameEvent(Entity<MetaDataComponent> Ent, string? Result = null);
