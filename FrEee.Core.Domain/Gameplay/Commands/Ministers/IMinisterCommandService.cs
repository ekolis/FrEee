using FrEee.Plugins;

namespace FrEee.Gameplay.Commands.Ministers;

/// <summary>
/// Creates commands used to manage AI ministers for an empire.
/// </summary>
public interface IMinisterCommandService
	: IPlugin<IMinisterCommandService>
{
	IToggleMinistersCommand ToggleMinisters();
}