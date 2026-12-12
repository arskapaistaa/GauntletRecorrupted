using Godot;
using System;

public partial class GUI : Control
{
	[Export] private Label _fpsLabel = null;
	[Export] private Label _healthLabel = null;
	[Export] private AnimatedSprite2D _healthIndicator = null;
	[Export] private AnimatedSprite2D _exitIndicatorBumped = null;
	[Export] private AnimatedSprite2D _goosebumpEyes = null;
	[Export] private TextureRect Revolver = null;
	[Export] private TextureRect Shotgun = null;
	[Export] private TextureProgressBar _bearHealthbar = null;
	[Export] private AnimatedSprite2D _revolverAmmoSprite = null;
	[Export] private AnimatedSprite2D _shotgunAmmoSprite = null;
	[Export] private GpuParticles2D _exitOpenParticles = null;
	[Export] private GpuParticles2D _exitOpenParticlesSmall = null;

	private PlayerCharacter _player = null;
	private Level _currentLevel = null;
	private Enemy _bear = null;
	private float _currentReloadFraction = 0;
	private float _reloadFractionTimer = 0;
	private int _reloadFractionAmount = 0;
	private int _reloadFractionAmountMax = 0;

	public override void _Ready()
	{
		if (_player == null)
		{
			_player = Level.Current.Player;
			_player.PlayerHealthChanged += UpdateHealthIndicators;
		}

		if (_currentLevel == null)
		{
			_currentLevel = Level.Current;
			_currentLevel.ExitReady += OnExitReady;
		}

		if (_bear == null && _currentLevel.LevelID == 5)
		{
			if (Level.Current.Bear != null)
			{
				_bear = Level.Current.Bear;
			}

			_bear.BearHealthUpdated += OnBearHealthUpdated;

			if (_bearHealthbar != null)
			{
				_bearHealthbar.MaxValue = _bear.Health;
				_bearHealthbar.Visible = true;
				OnBearHealthUpdated();
			}
		}
		else
			{
				_bearHealthbar.Visible = false;
			}

		if (_player != null && _healthLabel != null)
		{
			UpdateHealthIndicators();
		}

		if (_exitIndicatorBumped != null)
		{
			_exitIndicatorBumped.Play("Closed");
			_exitIndicatorBumped.AnimationFinished += OnExitIndicatorBumpedAnimationFinished;
		}

		if (_exitOpenParticles != null)
		{
			_exitOpenParticles.Finished += OnExitOpenParticlesFinished;
		}

		if (_revolverAmmoSprite != null)
		{
			_revolverAmmoSprite.Frame = 6;
			_player.UpdateRevolverAmmo += UpdateRevolverAmmo;
		}

		if (_shotgunAmmoSprite != null)
		{
			_shotgunAmmoSprite.Frame = 6;
			_player.UpdateShotgunAmmo += UpdateShotgunAmmo;
		}

		if (_revolverAmmoSprite != null || _shotgunAmmoSprite != null)
		{
			_player.Reload += ReloadAnimation;
		}
	}

	public override void _ExitTree()
	{
		if (_player != null)
		{
			_player.PlayerHealthChanged -= UpdateHealthIndicators;
			_player.UpdateRevolverAmmo -= UpdateRevolverAmmo;
			_player.UpdateShotgunAmmo -= UpdateShotgunAmmo;
			_player.Reload -= ReloadAnimation;
		}

		if (_currentLevel != null)
		{
			_currentLevel.ExitReady -= OnExitReady;
		}

		if (_exitIndicatorBumped != null)
		{
			_exitIndicatorBumped.AnimationFinished -= OnExitIndicatorBumpedAnimationFinished;
		}

		if (_exitOpenParticles != null)
		{
			_exitOpenParticles.Finished -= OnExitOpenParticlesFinished;
		}

		if (_bear != null)
		{
			_bear.BearHealthUpdated -= OnBearHealthUpdated;
		}
    }

	public override void _Process(double delta)
	{
		if (_fpsLabel != null)
		{
			_fpsLabel.Text = Engine.GetFramesPerSecond().ToString();
		}

		if (_reloadFractionAmount > 0 && _reloadFractionTimer >= 0)
		{
			_reloadFractionTimer -= (float)delta;
			if (_reloadFractionTimer <= 0)
			{
				int ammo = _reloadFractionAmountMax;
				_reloadFractionAmount--;
				ammo -= _reloadFractionAmount;
				if (_player.GetWeaponType() == 0)
				{
					UpdateRevolverAmmo(ammo);
				}
				else if (_player.GetWeaponType() == 1)
				{
					UpdateShotgunAmmo(ammo);
				}
				_reloadFractionTimer = _currentReloadFraction;
			}
		}

		UpdateWeaponVisibility();

		if (_revolverAmmoSprite != null && _shotgunAmmoSprite != null && !_player.IsReloading())
		{
			if (_revolverAmmoSprite.Frame != _player.GetRevolverAmmo() || _shotgunAmmoSprite.Frame != _player.GetShotgunAmmo())
			{
				UpdateRevolverAmmo(_player.GetRevolverAmmo());
				UpdateShotgunAmmo(_player.GetShotgunAmmo());
			}
		}
	}

	private void UpdateWeaponVisibility()
	{
		if (_player.GetWeaponType() == 0)
		{
			if (Revolver != null)
			{
				Revolver.Visible = true;
			}
			if (Shotgun != null)
			{
				Shotgun.Visible = false;
			}
		}
		else if (_player.GetWeaponType() == 1)
		{
			if (Revolver != null)
			{
				Revolver.Visible = false;
			}
			if (Shotgun != null)
			{
				Shotgun.Visible = true;
			}
		}
	}

	public void UpdateHealthIndicators()
	{
		if (_player != null && _healthLabel != null)
		{
			_healthLabel.Text = _player.GetHealth().ToString();
		}

		// Hardcoded shit
		if (_player != null && _healthIndicator != null)
		{
			if (_player.GetHealth() > 75)
			{
				_healthIndicator.Frame = 0;
				return;
			}
			else if (_player.GetHealth() > 50)
			{
				_healthIndicator.Frame = 1;
				return;
			}
			else if (_player.GetHealth() > 25)
			{
				_healthIndicator.Frame = 2;
				return;
			}
			else
			{
				_healthIndicator.Frame = 3;
			}
		}
	}

	private void OnBearHealthUpdated()
    {
        if (_bearHealthbar != null)
		{
			_bearHealthbar.Value = _bear.Health;
		}
    }

	private void ReloadAnimation(int weaponType)
	{
		if (_revolverAmmoSprite == null)
		{
			return;
		}
		float reloadTime = 0;
		int ammoAmount = 0;
		if (weaponType == 0)
		{
			reloadTime = _player.GetRevolverReloadTime();
			ammoAmount = _player.GetRevolverMaxAmmo();
		}
		else if (weaponType == 1)
		{
			reloadTime = _player.GetShotgunReloadTime();
			ammoAmount = _player.GetShotgunMaxAmmo();
		}
		_currentReloadFraction = reloadTime / ammoAmount;
		_reloadFractionTimer = _currentReloadFraction;
		_reloadFractionAmount = ammoAmount;
		_reloadFractionAmountMax = ammoAmount;
	}

	private void UpdateShotgunAmmo(int ammo)
	{
		if (_shotgunAmmoSprite != null && _player != null)
		{
			_shotgunAmmoSprite.Frame = ammo;
		}
	}

	private void UpdateRevolverAmmo(int ammo)
	{
		if (_revolverAmmoSprite != null && _player != null)
		{
			_revolverAmmoSprite.Frame = ammo;
		}
	}

	private void OnExitReady()
	{
		if (_exitIndicatorBumped != null)
		{
			_exitIndicatorBumped.Play("Opening");
		}
		else
		{
			GD.PrintErr("GUI is missing Exit Indicator");
		}

		if (_exitOpenParticles != null)
		{
			_exitOpenParticles.Restart();
		}
		else
		{
			GD.PrintErr("GUI is missing Exit particles");
		}
	}

	private void GoosebumpDetection()
	{
		if (Node2D node in Area2D.GetOverlappingBodies())
		{
			if (node is Enemy e)
			{
				_goosebumpEyes.Play("Scared");
			}
		}
		else
		{
			_goosebumpEyes.Play("Default");
		}

	}

	private void OnExitOpenParticlesFinished()
	{
		if (_exitOpenParticlesSmall != null)
		{
			_exitOpenParticlesSmall.Emitting = true;
		}
	}

	private void OnExitIndicatorBumpedAnimationFinished()
	{
		if (_exitIndicatorBumped == null)
		{
			GD.PrintErr("GUI is missing Exit Indicator");
			return;
		}

		_exitIndicatorBumped.Play("Open");
	}
}