using Godot;
using System;
using System.Collections.Generic;

public partial class Enemy : Node2D
{
	
	int health;
	int maxHealth;
	List<string> actions = new List<string>();
	Node2D player;
	Node2D slotMachine;
	Button button;
	Timer attackTimer;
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
		
		
	}

	public override void _Process(double delta)
	{
		bar.Value = health;
	}
	public void Pressed()
	{
		slotMachine.Call("ClickedEnemy", this);
	}
	public void Reset(string name)
	{
		switch (name)
		{
			case "Ghoul":
			actions.Add("Bite");
			maxHealth = 15;
			GD.Print($"Reset as {name}");
				break;
			case "Bat":
				break;

		}
		health = maxHealth;
		bar.MaxValue = maxHealth;
		bar.Value = health;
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
