using Godot;
using System;
using System.Collections.Generic;
using System.Runtime;

public partial class SlotMachine : Node2D
{
	public List<string> slot1 = new List<string>();
	public List<string> slot2 = new List<string>();
	public List<string> slot3 = new List<string>();
	[Export]
	int slashDamage = 3;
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
	AnimatedSprite2D wheel1Anim;
	AnimatedSprite2D wheel2Anim;
	AnimatedSprite2D wheel3Anim;
	
	public override void _Ready()
	{
		crank.Pressed += Cranked;
		wheel1Button.Pressed += Wheel1Pressed;
		wheel2Button.Pressed += Wheel2Pressed;
		wheel3Button.Pressed += Wheel3Pressed;
		slot1.Add("Slash");
		
	}


	public override void _Process(double delta)
	{
	}
	public void LoadWheel(List<string> newWheel, string wheelToSwicth)
	{
		
	}
	public void Cranked()
	{
		GD.Print("shinji crack that soulja boy");
		slot1expended = false;
		slot2expended = false;
		slot3expended = false;
		Roll(slot1, "1");
		Roll(slot2, "2");
		Roll(slot3, "3");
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
					}
					break;
				case "2":
				if (slot2expended == false)
					{
						Action(slot2Status);
					}
					break;
				case "3":
				if (slot3expended == false)
					{
						Action(slot3Status);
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
			GD.Print(slot1Status);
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
			case "Slash":
			pickingTarget = true;
				break;
		}
	}
	public void ClickedEnemy(Node2D enemy)
	{
		if (pickingTarget == true)
		{
			switch (action)
			{
				case "Slash":
				enemy.Call("TakeDamage", slashDamage);
					break;
			}
		}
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
}
