using FrEee.Objects.Civilization;
using FrEee.Objects.Civilization.Diplomacy.Messages;

namespace FrEee.Gameplay.Commands.Messages;

public interface IMessageCommand
	: ICommand<Empire>
{
	IMessage Message { get; }
}
