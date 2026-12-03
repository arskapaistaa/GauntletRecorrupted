using Godot;
using System;

public partial class MainMenu : Control
{
	[Export] private AnimationPlayer _animations = null;
	[Export] private Control _grabFocusTitle = null;
	[Export] private Control _grabFocusSettings = null;
	[Export] private Control _grabFocusStats = null;
	[Export] private Control _grabFocusExit = null;
	public bool ComingFormInGameMenu = false;
	public override void _Ready()
	{
		GameManager.Instance.SetGameState(GameManager.GameState.Menu);

		if (_animations != null)
		{
			_animations.AnimationFinished += OnAnimationFinished;
		}
	}

    public override void _ExitTree()
    {
		if (_animations != null)
		{
			_animations.AnimationFinished -= OnAnimationFinished;
		}
    }

    public override void _Input(InputEvent @event)
    {
		if (_animations.IsPlaying())
		{
			return;
		}

        if (@event.IsActionPressed("Menu") && GameManager.Instance.CurrentGameState != GameManager.GameState.Settings)
		{
			if (_animations != null)
			{
				_animations.Play("OpenExitPanel");
			}
		}
    }

	private void OnAnimationFinished(StringName animName)
    {
        if (animName == "OpenSettings")
		{
			GameManager.Instance.SetGameState(GameManager.GameState.Settings);
			_grabFocusSettings.GrabFocus();
		}

		if (animName == "CloseSettings")
		{
			GameManager.Instance.SetGameState(GameManager.GameState.Menu);
			_grabFocusTitle.GrabFocus();
		}

		if (animName == "OpenStats")
		{
			if (_grabFocusStats != null)
			{
				_grabFocusStats.GrabFocus();
			}
		}

		if (animName == "OpenExitPanel")
		{
			if (_grabFocusExit != null)
			{
				_grabFocusExit.GrabFocus();
			}
		}

		if (animName == "CloseStats")
		{
			if (_grabFocusTitle != null)
			{
				_grabFocusTitle.GrabFocus();
			}
		}

		if (animName == "CloseExitPanel")
		{
			if (_grabFocusTitle != null)
			{
				_grabFocusTitle.GrabFocus();
			}
		}
    }

	public void GrabFocus(Control control)
	{
		if (control != null)
		{
			control.GrabFocus();
		}
	}
}
