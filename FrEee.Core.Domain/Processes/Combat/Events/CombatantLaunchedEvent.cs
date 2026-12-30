using FrEee.Extensions;
using FrEee.Objects.GameState;
using FrEee.Serialization;
using FrEee.Utility;

namespace FrEee.Processes.Combat.Events;

public class CombatantLaunchedEvent : BattleEvent
{
	public CombatantLaunchedEvent(IBattle battle, ICombatant launcher, ICombatant combatant, Vector2<int> position)
		: base(battle, combatant, position, position)
	{
		Launcher = launcher;
	}

	private GameReference<ICombatant> launcher { get; set; }

	[DoNotSerialize]
	public ICombatant Launcher
	{
		get => launcher?.Value ?? Battle?.StartCombatants?[launcher.ID];
		set => launcher = value.ReferViaGalaxy();
	}

}