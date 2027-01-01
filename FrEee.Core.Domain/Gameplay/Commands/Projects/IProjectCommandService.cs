using FrEee.Plugins;

namespace FrEee.Gameplay.Commands.Projects;

/// <summary>
/// Creates commands for empire wide projects such as research and espionage.
/// </summary>
public interface IProjectCommandService
    : IPlugin<IProjectCommandService>
{
    /// <summary>
    /// Creates an <see cref="IResearchCommand"/> to assign research spending.
    /// </summary>
    /// <returns></returns>
    IResearchCommand Research();
}