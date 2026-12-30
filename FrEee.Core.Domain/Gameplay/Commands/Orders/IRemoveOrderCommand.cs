using FrEee.Objects.Civilization;
using FrEee.Objects.Civilization.Orders;

namespace FrEee.Gameplay.Commands.Orders;

/// <summary>
/// A command which removes an <see cref="IOrder"/> from an <see cref="IOrderable"/>
/// </summary>
public interface IRemoveOrderCommand
	: IOrderCommand
{
}
