using Godot;

public partial class Bullet : Area2D
{
	[ExportCategory("Bullet Stats")]
	[Export(PropertyHint.Range, "0,100000,100")] public float RevolverBulletSpeed = 8000.0f;
	[Export(PropertyHint.Range, "0,100000,100")] public float ShotgunBulletSpeed = 6000.0f;
	[Export(PropertyHint.Range, "0,100,1")] public int RevolverBulletDamage = 10;
	[Export(PropertyHint.Range, "0,100,1")] public int ShotgunBulletDamage = 5;
	[Export(PropertyHint.Range, "0,10,0.1")] public float RevolverBulletLifetime = 2.0f;
	[Export(PropertyHint.Range, "0,10,0.1")] public float ShotgunBulletLifetime = 1.0f;
	/// <summary>
	/// Multiplier for critical strikes -> When enemy is in attack state
	/// </summary>
	[Export(PropertyHint.Range, "1,2,0.1,suffix:x dmg")] private float _criticalDmgMultiplier = 1.5f;
	[Export] private PackedScene _hitEffectScene = null;
	[Export(PropertyHint.Range, "0,1,0.05")] private float _shotgunHitEffectChance = 0.5f;
	private float Speed;
	private int Damage;
	private float Lifetime;
	private float _timeAlive = 0.0f;
	private int shotgunPierce = 1;

	public int WeaponType { get; private set; } = 0; // 0 for revolver, 1 for shotgun
	private Vector2 _direction = Vector2.Right;

	public void Initialize(Vector2 direction, int weaponType)
	{
		_direction = direction.Normalized();
		WeaponType = weaponType;

		switch (WeaponType)
		{
			case 0: // Revolver
				Speed = RevolverBulletSpeed;
				Damage = RevolverBulletDamage;
				Lifetime = RevolverBulletLifetime;
				break;
			case 1: // Shotgun
				Speed = ShotgunBulletSpeed;
				Damage = ShotgunBulletDamage;
				Lifetime = ShotgunBulletLifetime;
				break;
			default:
				GD.PrintErr($"Unknown weapon type: {WeaponType}");
				QueueFree();
				return;
		}

		Rotation = _direction.Angle();
	}

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	public override void _PhysicsProcess(double delta)
	{
		_timeAlive += (float)delta;
		if (_timeAlive >= Lifetime)
		{
			QueueFree();
			return;
		}

		GlobalPosition += _direction * Speed * (float)delta;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Enemy enemy)
		{
			if (enemy.ThisEnemyType == Enemy.EnemyType.Bear && WeaponType == 1)
			{
				Damage = Damage / 2;
			}
			// Check if enemy is in attack state. Return if true.
			if (enemy.Brain.CurrentState == Brain.State.Attack)
			{
				enemy.TakeDmg((int)(Damage * _criticalDmgMultiplier));
				return;
			}

			enemy.TakeDmg(Damage);
			if (WeaponType == 1)
			{
				shotgunPierce--;
				if (shotgunPierce >= 0)
				{
					return;
				}
			}
		}
		else if (body is EnemySpawner spawner)
		{
			// Half the shotgundmg
			if (WeaponType == 1)
			{
				spawner.TakeDmg(Damage / 2);
			}
			else
			{
				spawner.TakeDmg(Damage);
			}

		}
		else if (body is DiggableTiles tile)
		{
			tile.DamageTile(tile.LocalToMap(tile.ToLocal(GlobalPosition)), Damage);
			if (WeaponType == 0 || GD.Randf() < _shotgunHitEffectChance)
				SpawnHitEffect(GlobalPosition);
		}
		else if (body is Destroyable destroyable)
		{
			destroyable.TakeDmg(Damage);
		}
		QueueFree();
	}

	private void SpawnHitEffect(Vector2 position)
	{
		if (_hitEffectScene == null)
		{
			GD.PrintErr("Hit effect scene is not assigned.");
			return;
		}
		Node2D effect = _hitEffectScene.Instantiate<Node2D>();
		effect.GlobalPosition = position;
		effect.Rotation = _direction.Angle() + Mathf.Pi;
		GetTree().CurrentScene.AddChild(effect);
	}
}
