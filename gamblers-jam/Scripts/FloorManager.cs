using Godot;
using System;
using System.Collections.Generic;

public partial class FloorManager : Node2D
{

	int floor;
	float damageMultiplier;
	string optionA;
	string optionB;
	bool encountered;
	Player player;
	Inventory inventory;
	[Export]
	Sprite2D dealer;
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
	[Export]
	ColorRect Blackout;
	[Export]
	ColorRect Whiteout;
	Spells spells;
	SlotMachine slotMachine;
	List<string> encounters = new List<string> {"Diamond2", "Diamond2", "Diamond3", "Spade2", "Spade3", "Spade5", "Diamond3", "Clubs1"};
	public override void _Ready()
	{
		Blackout.Visible = false;
		inventory = GetNode<Inventory>("/root/Node2D/Inventory");
		player = GetNode<Player>("/root/Node2D/Player");
		slotMachine = GetNode<SlotMachine>("/root/Node2D/SlotMachine");
		spells = GetNode<Spells>("/root/Node2D/Spells");
		damageMultiplier = 1f;
		start.Pressed += StartGame;
		optionAButton.Pressed += ButtonAPressed;
		optionBButton.Pressed += ButtonBPressed;
		EndEncounter();
		//StartGame();
	}
	
	public override void _Process(double delta)
	{
		if (enemy1.health <= 0)
		{
			enemy1.Visible = false;
			enemy1.ProcessMode = ProcessModeEnum.Disabled;
		}
		if (enemy2.health <= 0)
		{
			enemy2.ProcessMode = ProcessModeEnum.Disabled;
			enemy2.Visible = false;
		}
		if (enemy3.health <= 0)
		{
			enemy3.ProcessMode = ProcessModeEnum.Disabled;
			enemy3.Visible = false;
		}
		if (enemy4.health <= 0)
		{
			enemy4.ProcessMode = ProcessModeEnum.Disabled;
			enemy4.Visible = false;
		}
		if (enemy1.health <= 0 && enemy2.health <= 0 && enemy3.health <= 0 && enemy4.health <= 0 && floor != 0 && encountered == false)
		{
			if (floor != 5)
			{
				Encounter();
				encountered = true;
				floor++;
			}
			else
			{
				Victory();
			}
			
		}
		optionAButton.TextureNormal = GD.Load<Texture2D>($"res://Sprites/{optionA}.png");
		optionBButton.TextureNormal = GD.Load<Texture2D>($"res://Sprites/{optionB}.png");
		if (player.health <= 0)
		{
			GameOver();
		}
	}
	public void StartGame()
	{
		if (Blackout.Visible == true)
		{
			GetTree().ReloadCurrentScene();
		}
		if (floor == 0)
		{
			slotMachine.Start();
			spells.Start();
			floor = 1;
		}
		NewFloor();
		start.Visible = false;
		//Encounter();
		
	}
	public void ButtonAPressed()
	{
		ButtonPressed(optionA);
	}
	public void ButtonBPressed()
	{
		ButtonPressed(optionB);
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
			case"Spade2":
			inventory.stashInv.Add(option);
			break;
			case"Spade3":
			inventory.stashInv.Add(option);
			break;
			case"Spade5":
			inventory.stashInv.Add(option);
			break;
			case"Chips2":
			inventory.stashInv.Add(option);
			break;
			case"Clubs1":
			inventory.stashInv.Add(option);
			break;
			case"Health1":
			player.maxHealth += 4;
			player.health += 4;
			break;
		}
		EndEncounter();
	}
	public void NewFloor()
	{
		switch (floor)
		{
			case 1:
			enemy1.ProcessMode = ProcessModeEnum.Inherit;
			enemy1.Reset("Ghoul");
			enemy2.health = 0;
			enemy3.health = 0;
			enemy4.health = 0;
				break;
			case 2:
			enemy1.ProcessMode = ProcessModeEnum.Inherit;
			enemy3.ProcessMode = ProcessModeEnum.Inherit;
			enemy1.Reset("Ghoul");
			enemy3.Reset("Bat");
			enemy2.health = 0;
			enemy4.health = 0;
				break;
			case 3:
			enemy2.ProcessMode = ProcessModeEnum.Inherit;
			enemy4.ProcessMode = ProcessModeEnum.Inherit;
			enemy2.Reset("BarTender");
			enemy4.Reset("Bat");
			enemy3.health = 0;
			enemy1.health = 0;
				break;
			case 4:
			enemy1.ProcessMode = ProcessModeEnum.Inherit;
			enemy2.ProcessMode = ProcessModeEnum.Inherit;
			enemy3.ProcessMode = ProcessModeEnum.Inherit;
			enemy4.ProcessMode = ProcessModeEnum.Inherit;
			enemy1.Reset("Ghoul");
			enemy2.Reset("Ghoul");
			enemy3.Reset("Harpy");
			enemy4.Reset("Bat");
				break;
			case 5:
			enemy1.ProcessMode = ProcessModeEnum.Inherit;
			enemy1.Reset("Boss");
				break;
			case 6:
			Victory();
				break;
		}
		spells.Start();
		inventory.Hide();
		encountered = false;
	}
	public void Encounter()
	{
		spells.Hide();
		dealer.Visible = true;
		slotMachine.slot1expended = true;
		slotMachine.slot1expended = true;
		slotMachine.slot1expended = true;
		optionAButton.Visible = true;
		optionBButton.Visible = true;
		optionA = encounters[GD.RandRange(0, encounters.Count -1)];
		encounters.Remove(optionA);

		optionB = encounters[GD.RandRange(1, encounters.Count -1)];
		encounters.Remove(optionB);
	}
	public void GameOver()
	{
		player.health = 1;
		if (Blackout.Visible == false)
		{
			Blackout.Visible = true;
			start.Visible = true;
		}
		
	}
	public void Victory()
	{
		Whiteout.Visible = true;
	}
	public List<Enemy> GetEnemies()
	{
		return new List<Enemy>(){enemy1, enemy2, enemy3, enemy4};
	}
	public void EndEncounter()
	{
		optionAButton.Visible = false;
		optionBButton.Visible = false;
		start.Visible = true;
		inventory.Show();
		inventory.ResetSwaps();
		start.Visible = true;
		dealer.Visible = false;
	}
}
