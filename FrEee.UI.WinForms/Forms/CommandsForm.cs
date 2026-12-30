using System;
using System.Drawing;
using FrEee.Objects.Civilization;
using FrEee.Objects.GameState;
using FrEee.UI.WinForms.Properties;
using FrEee.UI.WinForms.Utility.Extensions;

namespace FrEee.UI.WinForms.Forms;

public partial class CommandsForm : GameForm
{ 
	public CommandsForm()
	{
		InitializeComponent();

		try { this.Icon = new Icon(Resources.FrEeeIcon); } catch { }
	}

	private void CommandsForm_Load(object sender, EventArgs e)
	{
		lstCommands.Initialize(32, 32);
		foreach (var cmd in Empire.Current.Commands)
			lstCommands.AddItemWithImage(null, cmd.ToString(), cmd, (cmd.Executor is IPictorial p ? p.Icon : null));
	}
}