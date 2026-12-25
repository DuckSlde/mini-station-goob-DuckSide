// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Server.Chat.Managers;
using Content.Shared.Chat;
using Content.Shared.Store.Components;
using Robust.Shared.Player;

namespace Content.Goobstation.Server._Trauma.Heretic.Systems;

public sealed partial class HereticSystem
{
    /// <summary>
    /// Server half of the hook <see cref="SharedHereticSystem"/> left open: the store only exists on the server here.
    /// </summary>
    public override void UpdateStoreUi(EntityUid? user, Entity<StoreComponent> store)
    {
        _store.UpdateUserInterface(user, store, store);
    }

    /// <summary>
    /// Server half of the hook <see cref="SharedHereticSystem"/> left open: the chat manager only exists on the server here.
    /// </summary>
    public override void ChatMessageToOne(ICommonSession session, string message, string wrapMessage, Color? colorOverride)
    {
        _chatManager.ChatMessageToOne(ChatChannel.Server, message, wrapMessage, default, false, session.Channel, colorOverride);
    }
}
