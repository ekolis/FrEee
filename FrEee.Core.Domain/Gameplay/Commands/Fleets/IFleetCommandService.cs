using FrEee.Objects.Space;
using FrEee.Plugins;

namespace FrEee.Gameplay.Commands.Fleets;

/// <summary>
/// Creates various types of commands used for managing fleets.
/// </summary>
public interface IFleetCommandService
    : IPlugin<IFleetCommandService>
{
    ICreateFleetCommand CreateFleet(Fleet fleet, Sector sector);

    IDisbandFleetCommand DisbandFleet(Fleet fleet);

    IJoinFleetCommand JoinFleet(IMobileSpaceObject vehicle, Fleet fleet);

	IJoinFleetCommand JoinFleet(IMobileSpaceObject vehicle, ICreateFleetCommand command);

	ILeaveFleetCommand LeaveFleet(IMobileSpaceObject vehicle);
}