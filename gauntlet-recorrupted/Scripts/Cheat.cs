using Godot;
using System.Collections.Generic;
public partial class Cheat : Node
{
	[Export(PropertyHint.Range, "0.1,5,0.1")] private float _maxTimeBetweenInputs = 1.0f;
	[Signal] public delegate void CheatActivatedEventHandler();

	// Konami Code for the controller
	private static readonly JoyButton[] CheatSequenceController =
	{
		JoyButton.DpadUp, JoyButton.DpadUp,
		JoyButton.DpadDown, JoyButton.DpadDown,
		JoyButton.DpadLeft, JoyButton.DpadRight,
		JoyButton.DpadLeft, JoyButton.DpadRight,
		JoyButton.B, JoyButton.A
	};
	// Write GARETHMODE for keyboard and mouse
	private static readonly Key[] CheatSequenceKeyboard = {Key.G, Key.A, Key.R, Key.E, Key.T, Key.H, Key.M, Key.O, Key.D, Key.E};
	private enum InputType
	{
		Controller,
		Keyboard
	}

	private readonly List<JoyButton> _controllerInputs = new List<JoyButton>();
	private readonly List<Key> _keyboardInputs = new List<Key>();

	private float _controllerInputTimer = 0.0f;
	private float _keyboardInputTimer = 0.0f;

	public override void _Process(double delta)
	{
		if (_controllerInputs.Count > 0)
		{
			_controllerInputTimer -= (float)delta;
			if (_controllerInputTimer <= 0.0f)
				_controllerInputs.Clear();
		}
		if (_keyboardInputs.Count > 0)
		{
			_keyboardInputTimer -= (float)delta;
			if (_keyboardInputTimer <= 0.0f)
				_keyboardInputs.Clear();
		}
	}

	public override void _Input(InputEvent @event)
	{
		// keyboard input apparently needs to check for echo. When you hold a key down it creates multiple events
		// so we want to ignore the echo events
		if (@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo)
		{
			AddToList(_keyboardInputs, keyEvent.Keycode, InputType.Keyboard);
		}
		if (@event is InputEventJoypadButton joyEvent && joyEvent.Pressed)
		{
			AddToList(_controllerInputs, joyEvent.ButtonIndex, InputType.Controller);
		}
	}

	private void AddToList<T>(List<T> list, T input, InputType inputType)
	{
		list.Add(input);
		int latestInputIndex = list.Count - 1;
		bool isMatch = CompareIndexWithSequence(latestInputIndex, inputType);
		if (isMatch)
		{
			if (inputType == InputType.Controller)
				_controllerInputTimer = _maxTimeBetweenInputs;
			else if (inputType == InputType.Keyboard)
				_keyboardInputTimer = _maxTimeBetweenInputs;
			
			if (_controllerInputs.Count == CheatSequenceController.Length || _keyboardInputs.Count == CheatSequenceKeyboard.Length)
			{
				EmitSignal(SignalName.CheatActivated);
				_controllerInputs.Clear();
				_keyboardInputs.Clear();
			}
		}
	}

	private bool CompareIndexWithSequence(int index, InputType inputType)
	{
		if (inputType == InputType.Controller)
		{
			if (_controllerInputs[index] != CheatSequenceController[index])
			{
				JoyButton pressed = _controllerInputs[index];
				_controllerInputs.Clear();
				if (pressed == CheatSequenceController[0])
				{
					_controllerInputs.Add(pressed);
					_controllerInputTimer = _maxTimeBetweenInputs;
				}
				return false;
			}
			else
				return true;
		}
		else if (inputType == InputType.Keyboard)
		{
			if (_keyboardInputs[index] != CheatSequenceKeyboard[index])
			{
				Key pressed = _keyboardInputs[index];
				_keyboardInputs.Clear();
				if (pressed == CheatSequenceKeyboard[0])
				{
					_keyboardInputs.Add(pressed);
					_keyboardInputTimer = _maxTimeBetweenInputs;
				}
				return false;
			}
			else
				return true;
		}
		return false;
	}
}