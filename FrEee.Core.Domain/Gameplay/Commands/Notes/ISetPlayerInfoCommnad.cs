using FrEee.Objects.Civilization;

namespace FrEee.Gameplay.Commands.Notes;

/// <summary>
/// A command which sets the <see cref="PlayerInfo"/> of an <see cref="Empire"/>.
/// </summary>
public interface ISetPlayerInfoCommand
	: ICommand<Empire>
{
	PlayerInfo PlayerInfo { get; set; }
}
