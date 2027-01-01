using FrEee.Plugins;
using FrEee.Vehicles;

namespace FrEee.Gameplay.Commands.Designs;

/// <summary>
/// Creates various types of commands used for managing vehicle designs.
/// </summary>
public interface IDesignCommandService
	: IPlugin<IDesignCommandService>
{
	ICreateDesignCommand CreateDesign<T>(IDesign<T> design)
		where T : IVehicle;

	ISetObsoleteFlagCommand SetObsoleteFlag(IDesign design, bool isObsolete);
}
