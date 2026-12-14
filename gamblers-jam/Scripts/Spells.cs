using Godot;
using System;

public partial class Spells : Node2D
{
	Spell spellA = new Spell();
	Spell spellB = new Spell();
	Spell spellC = new Spell();
	[Export]
	GridContainer grid;
	[Export]
	Label chipsLabel;
	int spellACost = 4;
	int spellBCost = 2;
	int spellCCost = 6;
	SlotMachine slotMachine;
	Player player;
	public override void _Ready()
	{
		player = GetNode<Player>("/root/Node2D/Player");
		slotMachine = GetNode<SlotMachine>("/root/Node2D/SlotMachine");
		grid.Columns = 1;
		slotMachine.chips = 6;
		grid.AddChild(spellA);
		grid.AddChild(spellB);
		grid.AddChild(spellC);
		spellA.Create("CurePoison", 4);
		spellB.Create("DiamondAndSpade", 2);
		spellC.Create("DiamondSpell", 6);
		spellA.Pressed += APresssed;
		spellB.Pressed += BPresssed;
		spellC.Pressed += CPresssed;
		spellA.Visible = false;
		spellB.Visible = false;
		spellC.Visible = false;
	}
	public void Start()
	{
		spellA.Visible = true;
		spellB.Visible = true;
		spellC.Visible = true;
	}
	public void Hide()
	{
		spellA.Visible = false;
		spellB.Visible = false;
		spellC.Visible = false;
	}
	public void APresssed()
	{
		if (slotMachine.chips >= spellA.cost)
		{
			SpellPressed(spellA.type, spellA.cost);
		}
	}
	public void BPresssed()
	{
		if (slotMachine.chips >= spellB.cost)
		{
			SpellPressed(spellB.type, spellB.cost);
		}	
	}
	public void CPresssed()
	{
		if (slotMachine.chips >= spellC.cost)
		{
			SpellPressed(spellC.type, spellC.cost);
		}	
	}

	public void SpellPressed(string spell, int cost)
	{
		switch (spell)
		{
			case"CurePoison":
			player.poisoned = false;
				break;
			case"DiamondAndSpade":
			GD.Print(spell);
			if (slotMachine.pickingTarget == false)
			{
				GD.Print(spell);
				slotMachine.pickingTarget = true;
				slotMachine.action = "Diamond1";
				player.shields += 2;
			}		
				break;
			case "DiamondSpell":
			if (slotMachine.pickingTarget == false)
			{
				slotMachine.action = "Diamond4";
				slotMachine.pickingTarget = true;
			}		
				break;
		}
		slotMachine.chips -= cost;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		chipsLabel.Text = Convert.ToString(slotMachine.chips);
	}
}
