using Godot;
using System;

public partial class Inventory : GridContainer
{

	[Export]
	PackedScene CellScene;
	SlotMachine slotMachine;
	public override void _Ready()
	{
		slotMachine = GetNode<SlotMachine>("/root/Node2D/SlotMachine");
		Columns = 4;
		for (int i = 0; i < 12; i++)
		{
			var cell = CellScene.Instantiate<InvetorySlot>();
			cell.Setup(i, slotMachine.GetInventory(i));
			cell.CellClicked += OnCellClicked;
			AddChild(cell);
		}
	}

	private void OnCellClicked(int index)
	{
		GD.Print("cellClicked");
	}
	public override void _Process(double delta)
	{
	}
}
