using Godot;
using System;
using System.Collections.Generic;

public partial class FloorManager : Node2D
{

	int floor;
	float damageMultiplier;
	string optionA;
	string optionB;
	Player player;
	Inventory inventory;
	[Export]
	TextureButton start;
	[Export]
	TextureButton optionAButton;
	[Export]
	TextureButton optionBButton;
	[Export]
	Enemy enemy1;
	[Export]
	Enemy enemy2;
	[Export]
	Enemy enemy3;
	[Export]
	Enemy enemy4;
	List<string> encounters = new List<string> {"Diamond2", "Diamond2", "Diamond3", "Spade2"};
	public override void _Ready()
	{
		inventory = GetNode<Inventory>("/root/Node2D/Inventory");
		player = GetNode<Player>("/root/Node2D/Player");
		damageMultiplier = 1f;
		start.Pressed += StartGame;
		optionAButton.Pressed += ButtonAPressed;
		StartGame();
		
	}
	
	public override void _Process(double delta)
	{
		if (enemy1.health == 0)
		{
			enemy1.Visible = false;
			enemy1.ProcessMode = ProcessModeEnum.Disabled;
		}
		if (enemy2.health == 0)
		{
			enemy2.ProcessMode = ProcessModeEnum.Disabled;
			enemy2.Visible = false;
		}
		if (enemy3.health == 0)
		{
			enemy3.ProcessMode = ProcessModeEnum.Disabled;
			enemy3.Visible = false;
		}
		if (enemy4.health == 0)
		{
			enemy4.ProcessMode = ProcessModeEnum.Disabled;
			enemy4.Visible = false;
		}
		if (enemy1.health == 0 && enemy2.health == 0 && enemy3.health == 0 && enemy4.health == 0)
		{
			Encounter();
			floor++;
			NewFloor();
		}
		optionAButton.TextureNormal = GD.Load<Texture2D>($"res://Sprites/{optionA}.png");
		optionBButton.TextureNormal = GD.Load<Texture2D>($"res://Sprites/{optionB}.png");
	}
	public void StartGame()
	{
		floor = 1;
		NewFloor();
		//Encounter();
		
	}
	public void ButtonAPressed()
	{
		ButtonPressed(optionA);
	}
	public void ButtonPressed(string option)
	{
		switch (option)
		{
			case"Diamond1":
			inventory.stashInv.Add(option);
			break;
			case"Diamond2":
			inventory.stashInv.Add(option);
			break;
			case"Diamond3":
			inventory.stashInv.Add(option);
			break;
			case"Clubs3":
			inventory.stashInv.Add(option);
			break;
			case"Clubs4":
			inventory.stashInv.Add(option);
			break;
			case"Chips1":
			inventory.stashInv.Add(option);
			break;
			case"Chips2":
			inventory.stashInv.Add(option);
			break;
			case"Health1":
			player.maxHealth += 4;
			player.health += 4;
			break;
		}
	}
	public void NewFloor()
	{
		switch (floor)
		{
			case 1:
			enemy1.Call("Reset", "Ghoul");
			enemy2.health = 0;
			enemy3.health = 0;
			enemy4.health = 0;
				break;
			case 2:
			enemy1.Call("Reset", "Ghoul");
			enemy1.Call("Reset", "Bat");
				break;
			case 3:
			enemy1.Call("Reset", "Ghoul");
				break;
			case 4:
			enemy1.Call("Reset", "Ghoul");
				break;
		}
	}
	public void Encounter()
	{
		optionAButton.Visible = true;
		optionBButton.Visible = true;
		optionA = encounters[GD.RandRange(0, encounters.Count -1)];
		encounters.Remove(optionA);

		optionB = encounters[GD.RandRange(1, encounters.Count -1)];
		encounters.Remove(optionB);

	}
}
