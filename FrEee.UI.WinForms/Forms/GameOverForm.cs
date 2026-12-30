using FrEee.Utility;
using FrEee.UI.WinForms.Objects;
using System;
using System.IO;
using System.Windows.Forms;
using SkiaSharp.Views.Desktop;

namespace FrEee.UI.WinForms.Forms;

public partial class GameOverForm : GameForm
{
	public GameOverForm(bool victory)
	{
		InitializeComponent();

		if (victory)
		{
			Text = "Victory!";
			pic.Image = Pictures.GetModImage(Path.Combine("Pictures", "Game", "Finale", "victory")).ToBitmap();
			Music.Play(MusicMode.GameOver, MusicMood.Upbeat);
		}
		else
		{
			Text = "Defeat!";
			pic.Image = Pictures.GetModImage(Path.Combine("Pictures", "Game", "Finale", "defeat")).ToBitmap();
			Music.Play(MusicMode.GameOver, MusicMood.Sad);
		}
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.OK;
		Close();
	}
}