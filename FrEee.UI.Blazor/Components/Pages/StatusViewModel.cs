using FrEee.Objects.Civilization;

namespace FrEee.UI.Blazor.Components.Pages;

public class StatusViewModel : PageViewModelBase
{
	public Empire? Empire => Empire.Current;
}
