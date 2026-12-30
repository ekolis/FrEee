using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FrEee.Extensions;
using FrEee.Objects.GameState;
using FrEee.UI.WinForms.Controls;
using FrEee.UI.WinForms.DataGridView;

namespace FrEee.UI.WinForms.Forms;

public partial class ScoresForm : GameForm
{
	public ScoresForm()
	{
		InitializeComponent();
	}

	private void ScoresForm_Load(object sender, EventArgs e)
	{
		// show graph
		foreach (var emp in Game.Current.Empires.ExceptSingle(null))
		{
			var dps = new List<double>();
			int s = 0;
			for (var i = 0; i <= Game.Current.TurnNumber; i++)
			{
				if (emp.Scores[i] == null)
					dps.Add(s); // carry over score from previous turn
				else
				{
					dps.Add(emp.Scores[i].Value);
					s = emp.Scores[i].Value;
				}
			}
			graph.Series.Add(new LineGraph.GraphSeries
			{
				Name = emp.Name,
				Color = emp.Color,
				DataPoints = dps,
			});
		}

		// show grid
		grid.CurrentGridConfig = new GridConfig();
		// TODO: restore image columns once we can convert an SKBitmap to WinForms bitmap before getting here
		//grid.CurrentGridConfig.Columns.Add(new GridColumnConfig("Icon", "Insignia", typeof(DataGridViewImageColumn), Color.White));
		grid.CurrentGridConfig.Columns.Add(new GridColumnConfig("Name", "Empire", typeof(DataGridViewTextBoxColumn), Color.White));
		grid.CurrentGridConfig.Columns.Add(new GridColumnConfig("Score", "Score", typeof(DataGridViewTextBoxColumn), Color.White, Format.UnitsBForBillions, Sort.Descending));
		grid.Data = Game.Current.Empires;
		grid.Initialize();
	}
}