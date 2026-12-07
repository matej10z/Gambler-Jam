using Godot;
using System;
using System.Net.Http;

public partial class Player : Node2D
{
	[Export]
	public int health;
	public int shields;
	public int mana;
	Node2D slotMachine;
	public override void _Ready()
	{
		slotMachine = GetNode<Node2D>("/root/Node2D/SlotMachine");
		slotMachine.Call("UpdateShields", 2);
	}

	public override void _Process(double delta)
	{
		
	}
	public void AddShields(int shieldsToAdd)
	{
		shields += shieldsToAdd;
		slotMachine.Call("UpdateShields", shieldsToAdd);
	}
	public void TakeDamage(int damage)
	{
		//GD.Print(damage);
		if(shields >= damage)
		{
			shields -= damage;
			slotMachine.Call("UpdateShields", -damage);
		}
		else if (shields > damage)
		{
			health -= damage - shields;
			shields -= damage;
			shields = 0;
		}
	}
}
