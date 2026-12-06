using Godot;
using System;
using System.Collections.Generic;

public partial class SlotMachine : Node2D
{
	public List<string> slot1 = new List<string>();
	public List<string> slot2 = new List<string>();
	public List<string> slot3 = new List<string>();
	string slot1Status;
	string slot2Status;
	string slot3Status;
	bool slot1expended;
	bool slot2expended;
	bool slot3expended;
	[Export]
	TextureButton crank;
	[Export]
	Button wheel1Button;
	[Export]
	Button wheel2Button;
	[Export]
	Button wheel3Button;
	public override void _Ready()
	{
		crank.Pressed += Cranked;
		wheel1Button.Pressed += Wheel1Pressed;
		wheel2Button.Pressed += Wheel2Pressed;
		wheel3Button.Pressed += Wheel3Pressed;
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
	}
	

	public void wheelPressed(string slot)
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

	public void Action(string action)
	{
		GD.Print("action");
		switch (action)
		{
			
		}
	}
	public void Wheel1Pressed()
	{
		wheelPressed("1");
	}
	public void Wheel2Pressed()
	{
		wheelPressed("2");
	}
	public void Wheel3Pressed()
	{
		wheelPressed("3");
	}
}
