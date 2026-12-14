using Godot;
using System;

public partial class Pause : Node2D
{
	[Export]
	TextureButton pauseButton;
	bool paused = false;
	public override void _Ready()
	{
		pauseButton.Pressed += Paused;
	}

	public void Paused()
	{
		if (paused == false)
		{
			paused = true;
			GetTree().Paused = true;
		}
		else
		{
			paused = false;
			GetTree().Paused = false;
		}
	}
	public override void _Process(double delta)
	{
	}
}
