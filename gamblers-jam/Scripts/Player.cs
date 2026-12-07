using Godot;
using System;
using System.Net.Http;

public partial class Player : Node2D
{
	[Export]
	public int health;
	public int shields;
	public int mana;
	public override void _Ready()
	{
		
	}

	public override void _Process(double delta)
	{
		
	}
	public void TakeDamage(int damage)
	{
		//GD.Print(damage);
		if(shields >= damage)
		{
			shields -= damage;
		}
		else if (shields > damage)
		{
			health -= damage - shields;
			shields -= damage;
			shields = 0;
		}
	}
}
