using FrEee.Plugins;
using FrEee.UI.Blazor.Components;
using FrEee.Utility;
using Microsoft.AspNetCore.Hosting.StaticWebAssets;

namespace FrEee.UI.Blazor;

/// <summary>
/// Command line utility for FrEee for use by the Windows Forms UI.
/// </summary>
public class BlazorCommandLine
	: CommandLine
{
	public override void LoadUIPlugins()
	{
		DI.RegisterSingleton<IGuiController, GuiController>();
		// TODO: implement client settings in Blazor app if needed?
		//DI.RegisterSingleton<IClientSettingsPersister, ClientSettingsPersister>();
	}

	public override void DisplayMessage(string message)
	{
		Console.WriteLine(message);
	}

	public override ReturnValue DisplaySyntax()
	{
		DisplayMessage(
			@"Syntax:

FrEee.UI.Blazor: run web app

FrEee.UI.Blazor --help: display this help");
		return ReturnValue.SyntaxError;
	}

	public override ReturnValue PerformDefaultAction()
	{
		var builder = WebApplication.CreateBuilder();

		// Add services to the container.
		builder.Services.AddRazorComponents()
			.AddInteractiveServerComponents();

		StaticWebAssetsLoader.UseStaticWebAssets(builder.Environment, builder.Configuration);

		var app = builder.Build();

		// Configure the HTTP request pipeline.
		if (!app.Environment.IsDevelopment())
		{
			app.UseExceptionHandler("/Error", createScopeForErrors: true);
			// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
			app.UseHsts();
		}

		app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
		app.UseHttpsRedirection();

		app.UseAntiforgery();

		app.MapStaticAssets();
		app.MapRazorComponents<App>()
			.AddInteractiveServerRenderMode();

		app.Run();

		return ReturnValue.Success;
	}

	public override ReturnValue DisplayHostConsole()
	{
		throw new NotImplementedException();
	}

	public override ReturnValue PlayTurn(string? plrfile = null)
	{
		throw new NotImplementedException();
	}

	public override bool PromptYesNo(string prompt, string title)
	{
		DisplayMessage($"{title}: {prompt} [yn]");
		char? key = null;
		do
		{
			key = Console.ReadKey().KeyChar.ToString().ToLower()[0];
		} while (!"yn".Contains(key.Value));

		return key == 'y';
	}

	protected override bool IncludeGuiPlugins => true;
}