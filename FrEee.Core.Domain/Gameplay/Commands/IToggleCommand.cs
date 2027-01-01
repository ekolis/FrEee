namespace FrEee.Gameplay.Commands;

/// <summary>
/// A command which enables or disables something.
/// </summary>
public interface IToggleCommand
	: ICommand
{
	/// <summary>
	/// Is the toggle enabled or disabled?
	/// </summary>
	bool IsToggleEnabled { get; set; }
}
