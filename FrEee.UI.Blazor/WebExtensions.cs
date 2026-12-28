using System.Drawing;
using FrEee.UI.Blazor.Components.Pages;
using FrEee.Utility;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrEee.UI.Blazor
{
	public static class WebExtensions
	{
		extension(Color color)
		{
			public string ToRgba()
			{
				var argb = color.ToArgb().ToString("x8");
				return argb.Substring(2) + argb.Substring(0, 2);
			}
		}

		private const string ScreenNotImplementedMessage = "This screen is not implemented in the Blazor UI.";
		
		extension(Screen screen)
		{
			public string PagePath => screen switch
			{
				Screen.ActivateAbility => PagePaths.ActivateAbility,
				Screen.BattleReplay => PagePaths.BattleReplay,
				Screen.BattleResults => PagePaths.BattleResults,
				Screen.BlazorTest => // BlazorTest view does not exist in the Blazor UI
					throw new ArgumentOutOfRangeException(nameof(screen), screen,
						ScreenNotImplementedMessage),
				Screen.CargoTransfer => PagePaths.CargoTransfer,
				Screen.CombatSimulator => PagePaths.CombatSimulator,
				Screen.Commands => PagePaths.Commands,
				Screen.ConstructionQueue => PagePaths.ConstructionQueue,
				Screen.ConstructionQueueList => PagePaths.ConstructionQueueList,
				Screen.CultureComparison => PagePaths.CultureComparison,
				Screen.Debug => PagePaths.Debug,
				Screen.DesignList => PagePaths.DesignList,
				Screen.Diplomacy => PagePaths.Diplomacy,
				Screen.Editor => PagePaths.Editor,
				Screen.EmpireList => PagePaths.EmpireList,
				Screen.EmpireSetup => PagePaths.EmpireSetup,
				Screen.FleetTransfer => PagePaths.FleetTransfer,
				Screen.GameOver => PagePaths.GameOver,
				Screen.GameSetup => PagePaths.GameSetup,
				Screen.HostConsole => PagePaths.HostConsole,
				Screen.HullPicker => PagePaths.HullPicker,
				Screen.Log => // TODO: add log page
					throw new ArgumentOutOfRangeException(nameof(screen), screen,
						ScreenNotImplementedMessage),
				Screen.MainGame => PagePaths.MainGame,
				Screen.MainMenu => PagePaths.Home,
				Screen.Ministers => PagePaths.Ministers,
				Screen.ModErrors => PagePaths.ModErrors,
				Screen.ModPicker => PagePaths.ModPicker,
				Screen.MountPicker => PagePaths.MountPicker,
				Screen.Options => PagePaths.Options,
				Screen.PlanetList => PagePaths.PlanetList,
				Screen.Recycle => PagePaths.Recycle,
				Screen.Research => PagePaths.Research,
				Screen.Scores => PagePaths.Scores,
				Screen.SearchBoxResults => PagePaths.SearchBoxResults,
				Screen.ShipList => PagePaths.ShipList,
				Screen.SpaceObjectPicker => PagePaths.SpaceObjectPicker,
				Screen.Status => PagePaths.Status,
				Screen.TechTree => // TODO: add tech tree page
					throw new ArgumentOutOfRangeException(nameof(screen), screen,
						ScreenNotImplementedMessage),
				Screen.VehicleDesign => PagePaths.VehicleDesign,
				_ => throw new ArgumentOutOfRangeException(nameof(screen), screen, ScreenNotImplementedMessage)
			};
		}
	}
}
