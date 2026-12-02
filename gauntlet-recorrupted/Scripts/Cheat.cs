using Godot;
using System.Collections.Generic;

public partial class Cheat : Node
{
	[Export(PropertyHint.Range, "0.1,5,0.1")] private float _maxTimeBetweenInputs = 1.0f;

	[Signal] public delegate void CheatActivatedEventHandler();

	private static readonly JoyButton[] ControllerSequence =
	{
		JoyButton.DpadUp, JoyButton.DpadUp,
		JoyButton.DpadDown, JoyButton.DpadDown,
		JoyButton.DpadLeft, JoyButton.DpadRight,
		JoyButton.DpadLeft, JoyButton.DpadRight,
		JoyButton.B, JoyButton.A
	};

	private static readonly Key[] KeyboardSequence =
	{
		Key.G, Key.A, Key.R, Key.E, Key.T,
		Key.H, Key.M, Key.O, Key.D, Key.E
	};

	private readonly List<JoyButton> _controllerInputs = new List<JoyButton>();
	private readonly List<Key> _keyboardInputs = new List<Key>();
	private ulong _lastControllerInputMs = 0;
	private ulong _lastKeyboardInputMs = 0;

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo)
		{
			HandleInput(_keyboardInputs, KeyboardSequence, keyEvent.Keycode, ref _lastKeyboardInputMs);
		}
		else if (@event is InputEventJoypadButton joyEvent && joyEvent.Pressed)
		{
			HandleInput(_controllerInputs, ControllerSequence, joyEvent.ButtonIndex, ref _lastControllerInputMs);
		}
	}

	private void HandleInput<T>(List<T> buffer, T[] sequence, T input, ref ulong lastInputMs)
	{
		ulong now = Time.GetTicksMsec();
		ulong maxDelayMs = (ulong)(_maxTimeBetweenInputs * 1000.0f);

		if (buffer.Count > 0 && now - lastInputMs > maxDelayMs)
		{
			buffer.Clear();
		}
		lastInputMs = now;

		buffer.Add(input);
		if (buffer.Count > sequence.Length)
		{
			buffer.RemoveAt(0);
		}

		if (MatchesSequence(buffer, sequence))
		{
			_keyboardInputs.Clear();
			_controllerInputs.Clear();
			EmitSignal(SignalName.CheatActivated);
		}
	}

	private bool MatchesSequence<T>(List<T> buffer, T[] sequence)
	{
		if (buffer.Count != sequence.Length)
		{
			return false;
		}

		EqualityComparer<T> comparer = EqualityComparer<T>.Default;
		for (int i = 0; i < sequence.Length; i++)
		{
			if (!comparer.Equals(buffer[i], sequence[i]))
			{
				return false;
			}
		}
		return true;
	}
}