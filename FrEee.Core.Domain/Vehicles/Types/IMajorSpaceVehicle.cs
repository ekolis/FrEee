using FrEee.Objects.Civilization.CargoStorage;
using FrEee.Processes.Construction;

namespace FrEee.Vehicles.Types;

/// <summary>
/// A space vehicle which can contain cargo and build things.
/// Should not be a unit unless you want Matryosha ships...
/// </summary>
public interface IMajorSpaceVehicle
	: ISpaceVehicle, ICargoTransferrer, IConstructor
{
}