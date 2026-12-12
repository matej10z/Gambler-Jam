using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;

public partial class SlotMachine : Node2D
{
	public List<string> slot1 = new List<string>(){"Chip2", "Blank", "Diamond2", "Blank"};
	public List<string> slot2 = new List<string>(){"Diamond2", "Diamond1", "Diamond3", "Spade2"};
	public List<string> slot3 = new List<string>(){"Spade3", "Blank", "Diamond1", "Chip1"};
	[Export]
	int diamondDamage = 1;
	int chips;
	string slot1Status;
	string slot2Status;
	string slot3Status;
	string action;
	bool slot1expended;
	bool slot2expended;
	bool slot3expended;
	bool pickingTarget;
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
	AnimatedSprite2D wheel1Anim;
	AnimatedSprite2D wheel2Anim;
	AnimatedSprite2D wheel3Anim;
	Node2D player;
	[Export]
	Label shields;
	[Export]
	Timer cooldown;
	
	public override void _Ready()
	{
		wheel1Anim = GetNode<AnimatedSprite2D>("Wheel1Anim");
		wheel2Anim = GetNode<AnimatedSprite2D>("Wheel2Anim");
		wheel3Anim = GetNode<AnimatedSprite2D>("Wheel3Anim");
		player = GetNode<Node2D>("/root/Node2D/Player");
		crank.Pressed += Cranked;
		shields.Text = "0";
		wheel1Button.Pressed += Wheel1Pressed;
		wheel2Button.Pressed += Wheel2Pressed;
		wheel3Button.Pressed += Wheel3Pressed;
		//slot1.Add("Diamond1");
		//slot2.Add("Blank");
		//slot3.Add("Blank");
	}


	public override void _Process(double delta)
	{
		if (wheel1Anim.FrameProgress == 1  )
		{
			wheel1Anim.Play(slot1Status);
		}
		if (wheel2Anim.FrameProgress == 1)
		{
			wheel2Anim.Play(slot2Status);
		}
		if (wheel3Anim.FrameProgress == 1)
		{
			wheel3Anim.Play(slot3Status);
		}
		if (anim.FrameProgress == 1)
		{
			anim.Play("Idle");
		}
		GD.Print(slot1expended);
	}
	public void LoadWheel(List<string> newWheel, string wheelToSwicth)
	{
		
	}
	public void Cranked()
	{
		if (cooldown.TimeLeft == 0)
		{
			cooldown.Start(3);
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
				
			}
			if (GetCardType(slot1Status) == GetCardType(slot1Status))
			{
				
			}
			if (GetCardType(slot1Status) == GetCardType(slot1Status))
			{
				
			}
		}
	}
	

	public void WheelPressed(string slot)
	{
		if (pickingTarget == false)
		{
			switch (slot)
			{
				case "1":
				if (slot1expended == false)
					{
						Action(slot1Status);
						slot1expended = true;
					}
					break;
				case "2":
				if (slot2expended == false)
					{
						Action(slot2Status);
						slot2expended = true;
					}
					break;
				case "3":
				if (slot3expended == false)
					{
						Action(slot3Status);
						slot3expended = true;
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
			}
			pickingTarget = false;
		}
	}
	public string GetCardType(string card)
	{
		if (card.StartsWith("Diamond")) return "Diamond";
		if (card.StartsWith("Chip")) return "Chip";
		if (card.StartsWith("Club")) return "Club";
		if (card.StartsWith("Spade")) return "Spade";
		return card;
	}
	public void Bonus(string status)
	{
		switch (GetCardType(status))
		{
			case "Diamond":

				break;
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
