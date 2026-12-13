using Godot;
using System;
using System.Collections.Generic;

public partial class Enemy : Node2D
{
	
	public int health;
	public int maxHealth;
	public int dodgeChance;
	string name;
	List<string> actions = new List<string>();
	[Export]
	AnimatedSprite2D anim;
	[Export]
	AnimatedSprite2D fX;
	[Export]
	AudioStreamPlayer audio;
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
		fX.AnimationFinished += FxIntoIdle;
		FxIntoIdle();
		
	}

	public override void _Process(double delta)
	{
		bar.Value = health;
		anim.Play(name);
	}
	public void Pressed()
	{
		slotMachine.Call("ClickedEnemy", this);
	}
	public void Reset(string nameGive)
	{
		Visible = true;
		actions.Clear();
		name = nameGive;
		switch (name)
		{
			case "Ghoul":
			actions.Add("Bite");
			actions.Add("Bite");
			actions.Add("Lunge");
			maxHealth = 8;
			dodgeChance = 0;
				break;
			case "Bat":
			actions.Add("Bite");
			actions.Add("Bite");
			actions.Add("Lunge");
			maxHealth = 6;
			dodgeChance = 2;
				break;
			case "BarTender":
			actions.Add("Bite");
			actions.Add("BottleToss");
			actions.Add("Blank");
			maxHealth = 8;
			dodgeChance = 1;
				break;
			case "Harpy":
			actions.Add("Bite");
			actions.Add("StrongBite");
			actions.Add("Lunge");
			maxHealth = 8;
			dodgeChance = 2;
				break;
			case "Boss":
			actions.Add("StrongBite");
			actions.Add("Lunge");
			maxHealth = 16;
			dodgeChance = 2;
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
			player.Call("TakeDamage", 2, "Blank");
			fX.Play("Bite");
			audio.Play();
			audio.PitchScale = (float)GD.RandRange(0.95, 1.05);
				break;
			case "Lunge":
			player.Call("TakeDamage", 1, "Corrosion");
				break;
			case "BottleToss":
			player.Call("TakeDamage", 0, "Poison");
				break;
		}
		if (name != "Boss")
		{
			attackTimer.Start(GD.RandRange(3.0, 4.0));
		}
		else
		{
			attackTimer.Start(GD.RandRange(1.0, 2.0));
		}
		
	}
	public void TakeDamage(int damage)
	{
		if (GD.RandRange(1, 10) <= dodgeChance)
		{
			GD.Print("Dodged");
		}
		else
		{
			health -= damage;
		}
		
	}
	public void FxIntoIdle()
	{
		fX.Play("Blank");
	}
}
