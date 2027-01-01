using FrEee.Objects.GameState;
using FrEee.Persistence;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace FrEee.UI.Blazor;

public static class SessionExtensions
{
	extension(ProtectedSessionStorage session)
	{
		public async Task<GameID?> GetCurrentTurn()
		{
			return (await session.GetAsync<GameID?>(Keys.CurrentTurn)).Value;
		}

		public async Task SetCurrentTurn(GameID turn)
		{
			await session.SetAsync(Keys.CurrentTurn, turn);
			Game.Load(turn);
		}

		public async Task ClearCurrentTurn()
		{
			await session.DeleteAsync(Keys.CurrentTurn);
		}
	}

	private static class Keys
	{
		public const string CurrentTurn = "CurrentTurn";	
	}
}