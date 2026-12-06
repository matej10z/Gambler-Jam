using Godot;
using System;
using System.Collections.Generic;

public partial class Enemy : Node2D
{
	string name;
	Timer attackTimer;
	int hp;
	List<string> actions = new List<string>();
	public override void _Ready()
	{
		attackTimer = GetNode<Timer>("Timer");
		attackTimer.Timeout += Attack;
		switch (name)
		{
			case "Ghoul":
			actions.Add("Bite");
				break;
			case "Bat":
				break;

		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void Attack()
	{
		
	}
}
