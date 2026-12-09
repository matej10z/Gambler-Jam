using Godot;
using System;

public partial class FloorManager : Node2D
{

	int floor;
	float damageMultiplier;
	[Export]
	TextureButton start;
	[Export]
	Enemy enemy1;
	[Export]
	Enemy enemy2;
	[Export]
	Enemy enemy3;
	[Export]
	Enemy enemy4;
	public override void _Ready()
	{
		damageMultiplier = 1f;
		StartGame();
		start.Pressed += StartGame;
	}
	
	public override void _Process(double delta)
	{
		if (enemy1.health == 0)
		{
			enemy1.Visible = false;
			enemy1.ProcessMode = ProcessModeEnum.Disabled;
			
			GD.Print("Hes Dead");
		}
		if (enemy2.health == 0)
		{
			enemy2.ProcessMode = ProcessModeEnum.Disabled;
			enemy2.Visible = false;
			GD.Print("Hes Dead");
		}
		if (enemy3.health == 0)
		{
			enemy3.ProcessMode = ProcessModeEnum.Disabled;
			enemy3.Visible = false;
			GD.Print("Hes Dead");
		}
		if (enemy4.health == 0)
		{
			enemy4.ProcessMode = ProcessModeEnum.Disabled;
			enemy4.Visible = false;
			GD.Print("Hes Dead");
		}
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
			enemy2.ProcessMode = ProcessModeEnum.Disabled;
			enemy2.Visible = false;
			enemy3.ProcessMode = ProcessModeEnum.Disabled;
			enemy3.Visible = false;
			enemy4.ProcessMode = ProcessModeEnum.Disabled;
			enemy4.Visible = false;
				break;
			case 2:
			enemy1.Call("Reset", "Ghoul");
				break;
			case 3:
			enemy1.Call("Reset", "Ghoul");
				break;
			case 4:
			enemy1.Call("Reset", "Ghoul");
				break;
		}
	}
}
