using System.ComponentModel.Composition;
using FrEee.Objects.Civilization.Diplomacy.Messages;
using FrEee.Objects.GameState;
using FrEee.Objects.Space;
using FrEee.Objects.Technology;
using FrEee.Plugins;
using FrEee.Processes.Combat;
using FrEee.UI.Blazor.Components.Pages;
using FrEee.Utility;
using FrEee.Vehicles;
using Microsoft.AspNetCore.Components;
using Screen = FrEee.Utility.Screen;

namespace FrEee.UI.Blazor;

[Export(typeof(IPlugin))]
public class GuiController
	: Plugin<IGuiController>, IGuiController
{
	public override string Name { get; } = "GuiController";

	public override IGuiController Implementation => this;

	[Inject]
	public NavigationManager Navigation { get; set; }

	public void Close(Screen screen)
	{
		// TODO: have a screen stack so we know what screen to display when one is closed
	}

	public void CloseGame()
	{
		ReturnToMainMenu();
	}

	public void Exit()
	{
		// can't really exit a web app...
		ReturnToMainMenu();
	}

	public void Focus(ISpaceObject context)
	{
		Show(Screen.MainGame, context);
	}

	public void Focus(StarSystem context)
	{
		Show(Screen.MainGame, context);
	}

	public void Focus(Technology context)
	{
		Show(Screen.Research, context);
	}

	public void Focus(IHull context)
	{
		Show(Screen.VehicleDesign, context);
	}

	public void Focus(IBattle context)
	{
		Show(Screen.BattleResults, context);
	}

	public void Focus(IMessage context)
	{
		Show(Screen.Diplomacy, context);
	}

	public void Hide(Screen screen)
	{
		// TODO: have a screen stack so we know what screen to display when one is hidden
	}

	public void ReturnToMainMenu()
	{
		// TODO: should we unload the current game before returning, or leave it loaded?
		//Game.Current = null;
		Show(Screen.MainGame);
	}

	public void Show(Screen screen)
	{
		Navigation.NavigateTo(screen.PagePath);
	}

	public void Show<T>(Screen screen, T? context)
	{
		// TODO: load context object
		Navigation.NavigateTo(screen.PagePath);
	}

	public void InitializeClientSettings()
	{
		// TODO: initialize client settings, once we have some
		/*// create instance
		ClientSettings.Instance = new()
		{
			MasterVolume = 100,
			MusicVolume = 100,
			EffectsVolume = 100
		};
		ClientSettings.Instance.InitializePlanetList();
		ClientSettings.Instance.InitializeShipList();*/
	}

	public void SaveClientSettings()
	{
		// TODO: save client settings, once we have some
		//DI.Get<IClientSettingsPersister>().Save(ClientSettings.Instance);
	}

	public void LoadClientSettings()
	{
		// TODO: load client settings, once we have some
		//ClientSettings.Instance = DI.Get<IClientSettingsPersister>().Load();
	}
}
