using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;

public partial class SlotMachine : Node2D
{
	public List<string> slot1 = new List<string>();
	public List<string> slot2 = new List<string>();
	public List<string> slot3 = new List<string>();
	[Export]
	int diamondDamage = 1;
	public int chips;
	string slot1Status;
	string slot2Status;
	string slot3Status;
	public string action;
	public bool slot1expended;
	public bool slot2expended;
	public bool slot3expended;
	string bonusStatus;
	public bool pickingTarget;
	[Export]
	TextureButton crank;
	[Export]
	Button wheel1Button;
	[Export]
	Button wheel2Button;
	[Export]
	Button wheel3Button;
	[Export]
	AnimatedSprite2D anim;
	[Export]
	Button bonusButton;
	[Export]
	AnimatedSprite2D bonusAnim;
	[Export]
	AnimatedSprite2D mouseEffect;
	AnimatedSprite2D wheel1Anim;
	AnimatedSprite2D wheel2Anim;
	AnimatedSprite2D wheel3Anim;
	Player player;
	[Export]
	Label shields;
	[Export]
	Timer cooldown;
	[Export]
	TextureProgressBar hpBar;
	[Export]
	AudioStreamPlayer spinSFX;
	[Export]
	AudioStreamPlayer selectSFX;
	[Export]
	Label bonus;
	FloorManager floorManager;
	
	public override void _Ready()
	{
		mouseEffect.Position = GetLocalMousePosition();
		wheel1Anim = GetNode<AnimatedSprite2D>("Wheel1Anim");
		wheel2Anim = GetNode<AnimatedSprite2D>("Wheel2Anim");
		wheel3Anim = GetNode<AnimatedSprite2D>("Wheel3Anim");
		player = GetNode<Player>("/root/Node2D/Player");
		floorManager = GetNode<FloorManager>("/root/Node2D/FloorManager");
		crank.Pressed += Cranked;
		bonusButton.Pressed += Bonus;
		shields.Text = "0";
		wheel1Button.Pressed += Wheel1Pressed;
		wheel2Button.Pressed += Wheel2Pressed;
		wheel3Button.Pressed += Wheel3Pressed;
		wheel1Anim.Play("Blank");
		bonusStatus = "Blank";
		Visible = false;
	}

	public void Start()
	{
		Visible = true;
		slot1.Clear();
		slot2.Clear();
		slot3.Clear();
		slot1.AddRange(new[]{"Spade2", "Blank", "Chip1", "Blank"});
		slot2.AddRange(new[]{"Spade3", "Diamond1", "Diamond3", "Spade2"});
		slot3.AddRange(new[]{"Spade3", "Blank", "Diamond1", "Clubs1"});
		pickingTarget = false;
	}

	public override void _Process(double delta)
	{
		mouseEffect.Position = GetLocalMousePosition();
		if (pickingTarget == true)
		{
			mouseEffect.Visible = true;
		}
		else
		{
			mouseEffect.Visible = false;
		}
		if (wheel1Anim.FrameProgress == 1)
		{
			wheel1Anim.Play(slot1Status);
			if (slot1expended == true)
			{
				wheel1Anim.Play("Blank");
			}
		}
		if (wheel2Anim.FrameProgress == 1)
		{
			wheel2Anim.Play(slot2Status);
			if (slot2expended == true)
			{
				wheel2Anim.Play("Blank");
			}
		}
		if (wheel3Anim.FrameProgress == 1)
		{
			wheel3Anim.Play(slot3Status);
			if (slot3expended == true)
			{
				wheel3Anim.Play("Blank");
			}
		}
		if (bonusStatus != "Blank")
		{
			bonusAnim.Play("Bonus");
		}
		else
		{
			bonusAnim.Play("NoBonus");
		}
		if (anim.FrameProgress == 1)
		{
			anim.Play("Idle");
		}
		hpBar.MaxValue = player.maxHealth;
		hpBar.Value = player.health;
		bonus.Text = "BONUS";
		shields.Text = Convert.ToString(player.shields);
	}
	public void LoadWheel(List<string> newWheel, string wheelToSwicth)
	{
		switch (wheelToSwicth)
		{
			case "1":
			slot1 = new List<string>(newWheel);
				break;
			case "2":
			slot2 = new List<string>(newWheel);
				break;
			case "3":
			slot3 = new List<string>(newWheel);
				break;
		}
	}
	public void Cranked()
	{
		if (cooldown.TimeLeft == 0)
		{
			bonusStatus = "Blank";
			cooldown.Start(3);
			spinSFX.Play();
			anim.Play("Crank");
			slot1expended = false;
			slot2expended = false;
			slot3expended = false;
			wheel1Anim.Play("Spin1");
			wheel2Anim.Play("Spin2");
			wheel3Anim.Play("Spin3");
			Roll(slot1, "1");
			Roll(slot2, "2");
			Roll(slot3, "3");
			if (GetCardType(slot1Status) == GetCardType(slot2Status))
			{
				bonusStatus = slot1Status;
				GD.Print(bonusStatus);
				//Bonus(slot1Status);
			}
			if (GetCardType(slot2Status) == GetCardType(slot3Status))
			{
				//Bonus(slot2Status);
				bonusStatus = slot2Status;
				GD.Print(bonusStatus);
			}
			if (GetCardType(slot1Status) == GetCardType(slot3Status))
			{
				//Bonus(slot1Status);
				bonusStatus = slot3Status;
				GD.Print(bonusStatus);
			}
		}
	}
	

	public void WheelPressed(string slot)
	{
		if (pickingTarget == false)
		{
			selectSFX.PitchScale = (float)GD.RandRange(0.95, 1.05);
			switch (slot)
			{
				case "1":
				if (slot1expended == false)
					{
						Action(slot1Status);
						slot1expended = true;
						selectSFX.Play();
					}
					break;
				case "2":
				if (slot2expended == false)
					{
						Action(slot2Status);
						slot2expended = true;
						selectSFX.Play();
					}
					break;
				case "3":
				if (slot3expended == false)
					{
						Action(slot3Status);
						slot3expended = true;
						selectSFX.Play();
					}
					break;
			}
			
		}
		
	}
	public void Roll(List<string> rollingWheel, string slot)
	{
		switch (slot)
		{
			case "1":
			slot1Status = rollingWheel[GD.RandRange(0, rollingWheel.Count - 1)];
				break;
			case "2":
			slot2Status = rollingWheel[GD.RandRange(0, rollingWheel.Count - 1)];
				break;
			case "3":
			slot3Status = rollingWheel[GD.RandRange(0, rollingWheel.Count - 1)];
				break;
		}
	}

	public void Action(string tempAction)
	{
		action = tempAction;
		switch (action)
		{
			case "Diamond1":
			pickingTarget = true;
				break;
			case "Diamond2":
			pickingTarget = true;
				break;
			case "Diamond3":
			pickingTarget = true;
				break;
			case "Clubs1":
			pickingTarget = true;
				break;
			case "Spade2":
			player.Call("AddShields", 2);
				break;
			case "Spade3":
			player.Call("AddShields", 3);
				break;
			case "Spade5":
			player.Call("AddShields", 5);
				break;
			case "Chip1":
			chips += 1;
				break;
			case "Chip2":
			chips += 2;
				break;
			case "Heart2":
			player.health += 2;
				break;
		}
	}
	public void ClickedEnemy(Node2D enemy)
	{
		if (pickingTarget == true)
		{
			switch (action)
			{
				case "Diamond1":
				enemy.Call("TakeDamage", diamondDamage * 1);
					break;
				case "Diamond2":
				enemy.Call("TakeDamage", diamondDamage * 2);
					break;
				case "Diamond3":
				enemy.Call("TakeDamage", diamondDamage * 3);
					break;
				case "Diamond4":
				enemy.Call("TakeDamage", diamondDamage * 4);
					break;
				case "Clubs1":
				foreach(Enemy enemyd in floorManager.GetEnemies())
				{
					enemyd.TakeDamage(1);
				}
					break;
			}
			pickingTarget = false;
		}
	}
	public string GetCardType(string card)
	{
		if (card.StartsWith("Diamond")) return "Diamond";
		if (card.StartsWith("Chip")) return "Chip";
		if (card.StartsWith("Club")) return "Clubs";
		if (card.StartsWith("Spade")) return "Spades";
		return card;
	}
	public void Bonus()
	{
		if (bonusStatus != "Blank")
		{
			switch (GetCardType(bonusStatus))
			{
				case "Diamond":
				foreach(Enemy enemy in floorManager.GetEnemies())
				{
					enemy.TakeDamage(1);
				}
				
					break;
				case "Spades":
				player.shields *= 2;
					break;
			}
			bonusStatus = "Blank";
		}
		
	}
	public List<string> GetInventory2()
	{
		List<string> onePlusTwo = slot1.Concat(slot2).ToList();
		return onePlusTwo.Concat(slot3).ToList();
	}
	public void UpdateShields(int change)
	{
		GD.Print(Convert.ToString(Convert.ToInt16(shields.Text) + change));
		shields.Text = Convert.ToString(Convert.ToInt16(shields.Text) + change);
	}
	public void Wheel1Pressed()
	{
		GD.Print("pressed");
		WheelPressed("1");
	}
	public void Wheel2Pressed()
	{
		WheelPressed("2");
	}
	public void Wheel3Pressed()
	{
		WheelPressed("3");
	}
	public bool CanIHover()
	{
		if (cooldown.TimeLeft == 0)
		{
			return true;
		}
		else
		{
			return false;
		}
	}
}
