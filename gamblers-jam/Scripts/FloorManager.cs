using Godot;
using System;

public partial class FloorManager : Node2D
{

	int floor;
	float damageMultiplier;
	[Export]
	TextureButton start;
	[Export]
	Node2D enemy1;
	[Export]
	Node2D enemy2;
	[Export]
	Node2D enemy3;
	[Export]
	Node2D enemy4;
	public override void _Ready()
	{
		
		damageMultiplier = 1f;
		NewFloor();
		start.Pressed += StartGame;
	}
	
	public override void _Process(double delta)
	{
		
	}
	public void StartGame()
	{
		floor = 1;
		NewFloor();
	}
	public void NewFloor()
	{
		switch (floor)
		{
			case 1:
			enemy1.Call("Reset", "Ghoul");
				break;
		}
	}
}
