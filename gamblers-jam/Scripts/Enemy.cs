using Godot;
using System;
using System.Collections.Generic;

public partial class Enemy : Node2D
{
	[Export]
	string name;
	Timer attackTimer;
	int health;
	List<string> actions = new List<string>();
	Node2D player;
	Node2D slotMachine;
	Button button;
	TextureProgressBar bar;
	public override void _Ready()
	{
		attackTimer = GetNode<Timer>("Timer");
		button = GetNode<Button>("Button");
		bar = GetNode<TextureProgressBar>("HealthBar");
		player = GetNode<Node2D>("/root/Node2D/Player");
		slotMachine = GetNode<Node2D>("/root/Node2D/SlotMachine");
		attackTimer.Start(-3);
		attackTimer.Timeout += Attack;
		button.Pressed += Pressed;
		switch (name)
		{
			case "Ghoul":
			actions.Add("Bite");
				break;
			case "Bat":
				break;

		}
	}

	public override void _Process(double delta)
	{
	}
	public void Pressed()
	{
		slotMachine.Call("ClickedEnemy", this);
	}
	public void Attack()
	{
		switch(actions[GD.RandRange(0, actions.Count - 1)])
		{
			case "Bite":
			//GD.Print("Bites");
			player.Call("TakeDamage", 4);
				break;
		}
		attackTimer.Start(-3);
	}
	public void TakeDamage(int damage)
	{
		GD.Print("hit");
		health -= damage;
	}
}
