using FrEee.UI.Blazor.Models;

namespace FrEee.UI.Blazor.Components.Pages;

public abstract class PageBase<TViewModel> : ViewBase<TViewModel>
	where TViewModel : ViewModelBase
{
}