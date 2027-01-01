using FrEee.Objects.Civilization;
using FrEee.Objects.GameState;
using FrEee.Objects.Space;

namespace FrEee.UI.Blazor.Components.Pages;

public class MainGameViewModel : PageViewModelBase
{
	public MainGameViewModel() : this(Game.Current)
	{
	}

	public MainGameViewModel(Game game)
	{
		Game = game;
		Empire = Game.CurrentEmpire;
		
		SelectedStarSystem = Game.Galaxy.StarSystemLocations.FirstOrDefault()?.Item;
		
		GalaxyMapVM = new GalaxyMapViewModel(Game.Galaxy);
		GalaxyMapVM.StarSystemClicked += (starSystem) => SelectedStarSystem = starSystem;
	}

	public Game Game { get; }
	public Empire Empire { get; }

	public StarSystem? SelectedStarSystem { get; set; }
	public Sector? SelectedSector { get; set; }
	public ISpaceObject? SelectedSpaceObject { get; set; }

	public GalaxyMapViewModel GalaxyMapVM { get; set; }
	public StarSystemViewModel StarSystemVM { get; set; } = new();
	public SearchBoxViewModel SearchBoxVM { get; set; } = new();
	public HistoryLogViewModel HistoryLogVM { get; set; } = new();

	public void EndTurn()
	{
		// End turn logic
	}
}
