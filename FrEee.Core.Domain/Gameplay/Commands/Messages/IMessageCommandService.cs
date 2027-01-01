using FrEee.Objects.Civilization.Diplomacy.Messages;
using FrEee.Plugins;

namespace FrEee.Gameplay.Commands.Messages;

/// <summary>
/// Creates commands allowing players to manage diplomatic messages.
/// </summary>
public interface IMessageCommandService
    : IPlugin<IMessageCommandService>
{
    IDeleteMessageCommand DeleteMessage(IMessage message);

    ISendMessageCommand SendMessage(IMessage message);
}