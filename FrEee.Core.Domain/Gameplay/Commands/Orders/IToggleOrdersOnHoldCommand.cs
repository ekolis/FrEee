using FrEee.Objects.Civilization;

namespace FrEee.Gameplay.Commands.Orders;

/// <summary>
/// A command which enables or disables orders being on hold for an <see cref="IOrderable"/>.
/// </summary>
public interface IToggleOrdersOnHoldCommand
	: IToggleCommand
{
}
