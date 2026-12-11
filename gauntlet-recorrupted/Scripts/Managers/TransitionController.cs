using Godot;
using System;

public partial class TransitionController : Node
{
	public static TransitionController Instance
	{
		get;
		private set;
	}

	private string _pathToNextScene = "";
	[Export] private AnimationPlayer _animationPlayer = null;
	[Export] private TextureRect _picture = null;
	[Export] private Label _tipLabel = null;
	[Export] private Texture2D[] _pictureTextures;
	[Export(PropertyHint.TypeString, "4/18:")] private string[] _tipText;
	private string[] _lastThreeTips = new string[3];
	[Signal] public delegate void TransitionFinishedEventHandler();

    public override void _EnterTree()
    {
        if (Instance == null)
		{
			Instance = this;
		}
		else if (Instance != this)
		{
			QueueFree();
			return;
		}

		if (_animationPlayer != null)
		{
			_animationPlayer.AnimationFinished += OnAnimationFinished;
		}
    }

    /// <summary>
    /// Plays transitions.
    /// List of animations: FadeInAndOut
    /// </summary>
    /// <param name="animationName">Set animation name here</param>
    public void PlayTransition(string animationName, string path)
	{
		if (animationName != "" && path != "")
		{
			_pathToNextScene = path;

			Instantiate();
			SlowDown();
			switch (animationName)
			{
				case "FadeInAndOut":
					_animationPlayer.Play("FadeIn");
					break;
			}
		}
	}

	private void Instantiate()
	{
		if (_picture != null)
		{
			_picture.Texture = _pictureTextures[GD.RandRange(0, _pictureTextures.Length - 1)];
		}

		if (_tipLabel != null)
		{
			_tipLabel.Text = _tipText[RandomizeTip(_tipText.Length)];
		}
	}
	private void OnAnimationFinished(StringName animName)
    {
		if (animName == "FadeIn")
		{
			GetTree().CallDeferred("change_scene_to_file", _pathToNextScene);

			GetTree().Paused = false;
			_animationPlayer.Play("FadeOut");
			EmitSignal(SignalName.TransitionFinished);
		}
    }

	private int RandomizeTip(int length)
	{
		int randomNum;
		while (true)
		{
			randomNum = GD.RandRange(0, length - 1);
			bool isDuplicate = false;
			for (int i = 0; i < _lastThreeTips.Length; i++)
			{
				if (_tipText[randomNum].Equals(_lastThreeTips[i]))
				{
					isDuplicate = true;
					break;
				}
			}
			if (!isDuplicate)
				break;
		}
		for (int i = 0; i < _lastThreeTips.Length - 1; i++)
		{
			_lastThreeTips[i] = _lastThreeTips[i + 1];
		}
		_lastThreeTips[_lastThreeTips.Length - 1] = _tipText[randomNum];
		return randomNum;
	}

	private void SlowDown()
	{
		Tween tween = CreateTween();
		tween.TweenProperty(Engine.Singleton, "time_scale", 0.2f, 0.5f);

		tween.Finished += () =>
		{
			GetTree().Paused = true;

			Tween tweenResume = CreateTween();
			tweenResume.TweenProperty(Engine.Singleton, "time_scale", 1f, 0.2f);
		};
	}
}
