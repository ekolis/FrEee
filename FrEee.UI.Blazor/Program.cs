using FrEee.UI;
using FrEee.UI.Blazor;

BlazorCommandLine commandLine = new();
	
try
{
	return (int)commandLine.Run(args, true);
}
catch (Exception ex)
{
	commandLine.Log(ex);
	
	// TODO: restart the web app? will this affect any logged in users or cause an infinite loop?
	return (int)CommandLine.ReturnValue.Crash;
}