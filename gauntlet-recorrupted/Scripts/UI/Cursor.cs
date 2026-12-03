using Godot;
using System;

public partial class Cursor : CanvasLayer
{
	[Export] private AnimatedSprite2D _cursorSprite;
	[Export] private PlayerCharacter _player;

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		_cursorSprite.ProcessMode = ProcessModeEnum.Pausable;

		if (_player.GetWeaponType() == 0)
		{
			_cursorSprite.Animation = "revolverAmmo";
			_cursorSprite.Frame = _player.GetRevolverAmmo();
		}
		else if (_player.GetWeaponType() == 1)
		{
			_cursorSprite.Animation = "shotgunAmmo";
			_cursorSprite.Frame = _player.GetShotgunAmmo();
		}

		_player.WeaponSwitched += OnWeaponSwitched;
		_player.UpdateRevolverAmmo += OnUpdateRevolverAmmo;
		_player.UpdateShotgunAmmo += OnUpdateShotgunAmmo;
		_player.Reload += OnReload;
		_cursorSprite.AnimationFinished += OnAnimationFinished;

		UpdateCursorVisibility();
	}

	public override void _ExitTree()
	{
		if (_player != null)
		{
			_player.WeaponSwitched -= OnWeaponSwitched;
			_player.UpdateRevolverAmmo -= OnUpdateRevolverAmmo;
			_player.UpdateShotgunAmmo -= OnUpdateShotgunAmmo;
			_player.Reload -= OnReload;
		}

		if (_cursorSprite != null)
		{
			_cursorSprite.AnimationFinished -= OnAnimationFinished;
		}

		Input.MouseMode = Input.MouseModeEnum.Visible;
	}

	public override void _Process(double delta)
	{
		UpdateCursorVisibility();

		if (_cursorSprite.Visible)
		{
			_cursorSprite.GlobalPosition = GetViewport().GetMousePosition();
		}
	}

	private void UpdateCursorVisibility()
	{
		bool isInGameplay = !GetTree().Paused && _player.IsAlive();
		bool showCustomCursor = isInGameplay && !GameManager.Instance.IsUsingController();

		_cursorSprite.Visible = showCustomCursor;

		Input.MouseModeEnum wantedMouseMode = isInGameplay ? Input.MouseModeEnum.Hidden : Input.MouseModeEnum.Visible;
		if (Input.MouseMode != wantedMouseMode)
		{
			Input.MouseMode = wantedMouseMode;
		}
	}

	private void OnWeaponSwitched(int newWeaponType)
	{
		switch (newWeaponType)
		{
			case 0: // Revolver
				_cursorSprite.Animation = "revolverAmmo";
				_cursorSprite.Frame = _player.GetRevolverAmmo();
				break;
			case 1: // Shotgun
				_cursorSprite.Animation = "shotgunAmmo";
				_cursorSprite.Frame = _player.GetShotgunAmmo();
				break;
			default:
				GD.PrintErr($"Unknown weapon type: {newWeaponType}");
				break;
		}
	}

	private void OnUpdateRevolverAmmo(int currentAmmo)
	{
		if (_cursorSprite.Animation == "revolverAmmo")
		{
			_cursorSprite.Frame = currentAmmo;
		}
	}

	private void OnUpdateShotgunAmmo(int currentAmmo)
	{
		if (_cursorSprite.Animation == "shotgunAmmo")
		{
			_cursorSprite.Frame = currentAmmo;
		}
	}

	private void OnReload(int weaponType)
	{
		switch (weaponType)
		{
			case 0: // Revolver
				_cursorSprite.Play("revolverReload");
				break;
			case 1: // Shotgun
				_cursorSprite.Play("shotgunReload");
				break;
			default:
				GD.PrintErr($"Unknown weapon type: {weaponType}");
				break;
		}
	}

	private void OnAnimationFinished()
	{
		if (_cursorSprite.Animation == "revolverReload")
		{
			_cursorSprite.Animation = "revolverAmmo";
			_cursorSprite.Frame = _player.GetRevolverAmmo();
		}
		else if (_cursorSprite.Animation == "shotgunReload")
		{
			_cursorSprite.Animation = "shotgunAmmo";
			_cursorSprite.Frame = _player.GetShotgunAmmo();
		}
	}
}