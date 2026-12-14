using Godot;
using System;
using System.Net.Http;

public partial class Player : Node2D
{
	[Export]
	public int health;
	public int maxHealth = 40;
	public int shields;
	public int mana;
	public bool poisoned = true;
	int poisonDamage = 1;
	Node2D slotMachine;
	[Export]
	Timer poisonTimer;
	public override void _Ready()
	{
		slotMachine = GetNode<Node2D>("/root/Node2D/SlotMachine");
		poisonTimer.Timeout += PoisonTimeOut;
		health = maxHealth;
	}

	void PoisonTimeOut()
	{
		if (poisoned == true)
		{
			TakeDamage(poisonDamage, "Blank");
			poisonTimer.Start(5);
		}
		
	}
	public void AddShields(int shieldsToAdd)
	{
		shields += shieldsToAdd;
		slotMachine.Call("UpdateShields", shieldsToAdd);
	}
	public void TakeDamage(int damage, string special)
	{
		switch (special)
		{
			case "Poison":
			poisoned = true;
			poisonTimer.Start(5);
			break;
			case "Corrosion":
			shields -= 4;
			break;
		}
		if(shields >= damage)
		{
			shields -= damage;
			//slotMachine.Call("UpdateShields", -damage);
		}
		else if (shields < damage && shields != 0)
		{
			health -= (damage - shields);
			shields -= damage;
			shields = 0;
		}
		else if (shields == 0)
		{
			health -= damage;
		}
		
	}
	public void CurePoison()
	{
		poisoned = false;
	}
}
