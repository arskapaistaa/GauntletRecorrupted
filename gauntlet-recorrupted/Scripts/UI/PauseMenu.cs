using Godot;
using System;

public partial class PauseMenu : Control
{
	[Export] private Button ResumeButton;
	[Export] private Button MainMenuButton;
	[Export] private Button SettingsButton;
	[Export] private Button SettingsCloseButton;
	[Export] private Label _playTimeLabel = null;
	[Export] private Control Settings;
	[Export(PropertyHint.File, "*.tscn")] private string MainMenuScene;

	private PlayerCharacter _player = null;

	public override void _Ready()
	{
		Visible = false;
		ResumeButton.Pressed += OnResumeButtonPressed;
		MainMenuButton.Pressed += OnMainMenuButtonPressed;
		SettingsButton.Pressed += OnSettingsButtonPressed;
		SettingsCloseButton.Pressed += OnSettingsCloseButtonPressed;

		_player = Level.Current.Player;
	}

    public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("Menu"))
		{
			if (Visible)
			{
				HidePauseMenu();
			}
			else if (CanPause())
			{
				ShowPauseMenu();
			}
		}
	}

	public void ShowPauseMenu()
	{
		GetTree().Paused = true;
		Visible = true;
		ResumeButton.GrabFocus();
		UpdatePlayTimeLabel();
	}

	private void HidePauseMenu()
	{
		GetTree().Paused = false;
		Visible = false;
	}

	private bool CanPause()
	{
		return _player != null && _player.IsAlive();
	}

	private void OnResumeButtonPressed()
	{
		HidePauseMenu();
	}

	private void OnMainMenuButtonPressed()
	{
		GameManager.Instance.ResetStats();

		GetTree().Paused = false;
		if (!string.IsNullOrEmpty(MainMenuScene))
		{
			GetTree().ChangeSceneToFile(MainMenuScene);
		}
	}

	private void OnSettingsButtonPressed()
    {
		if (Settings != null)
		{
			ResumeButton.Hide();
			MainMenuButton.Hide();
			SettingsButton.Hide();

			Settings.Visible = true;
			SettingsCloseButton.GrabFocus();
		}
    }

	private void OnSettingsCloseButtonPressed()
    {
        if (Settings != null)
		{
			ResumeButton.Show();
			MainMenuButton.Show();
			SettingsButton.Show();

			Settings.Visible = false;
			ResumeButton.GrabFocus();
		}
    }

	private void UpdatePlayTimeLabel()
	{
		if (_playTimeLabel != null)
		{
			TimeSpan time = TimeSpan.FromSeconds(GameManager.Instance.GetPlayTime());
			_playTimeLabel.Text = time.ToString();
		}
	}
}