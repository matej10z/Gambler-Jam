using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

public partial class Inventory : Node2D
{

	[Export]
	PackedScene CellScene;
	[Export]
	GridContainer stash;
	[Export]
	GridContainer wheels;
	[Export]
	Label swapsText;
	[Export]
	TextureButton open;
	SlotMachine slotMachine;
	InvetorySlot selectedStash;
	bool inventoryOpened;
	int swaps;
	public int maxSwaps = 3;
	string selected;
	bool hasSelected;
	public List<string> stashInv = new List<string>(){};
	List<string> slotInv = new List<string>();
	public override void _Ready()
	{
		slotMachine = GetNode<SlotMachine>("/root/Node2D/SlotMachine");
		swapsText.Visible = false;
		open.Pressed += OpenPressed;
		//ResetSwaps();
		//OpenInventory();
		stash.Position = new Vector2(this.Position.X + 150, stash.Position.Y);
	}
    public override void _Process(double delta)
    {
		swapsText.Text = ($"{swaps} / {maxSwaps}");
    }
	public void Show()
	{
		open.Visible = true;
	}
	public void Hide()
	{
		open.Visible = false;
	}
	public void OpenPressed()
	{
		if (inventoryOpened == true)
		{
			CloseInventory();
		}
		else
		{
			OpenInventory();
		}
	}
	public void OpenInventory()
	{
		inventoryOpened = true;
		Visible = true;
		swapsText.Visible = false;
		wheels.Columns = 4;
		stash.Columns = 2;
		slotInv = slotMachine.GetInventory2();
		for (int i = 0; i < 12; i++)
		{
			InvetorySlot cell = CellScene.Instantiate<InvetorySlot>();
			cell.Setup(i, slotInv[i]);
			cell.CellClicked += OnCellClicked;
			wheels.AddChild(cell);
		}
		swapsText.Visible = true;
		OpenStash();
	}
	public void CloseInventory()
	{
		swapsText.Visible = false;
		foreach (Node child in stash.GetChildren())
		{
			child.QueueFree();
		}
		foreach (Node child in wheels.GetChildren())
		{
			child.QueueFree();
		}
		inventoryOpened = false;
	}
	private void OnCellClicked(int index, InvetorySlot cell)
	{
		if (hasSelected == true && swaps != 0)
		{
			hasSelected = false;
			if (cell.type != "Blank")
			{
				GD.Print(swaps);
				stashInv.Remove(selectedStash.type);
				stashInv.Add(cell.type);
				selectedStash.type = cell.type;
			}
			else
			{
				stashInv.Remove(selectedStash.type);
				selectedStash.QueueFree();
			}
			cell.type = selected;
			cell.Setup(cell.index, cell.type);
			selectedStash.Setup(selectedStash.index, selectedStash.type);
			swaps -= 1;
		}
		else if(cell.type != "Blank" && hasSelected == false)
		{
			stashInv.Add(cell.type);
			cell.type = "Blank";
			cell.Setup(cell.index, cell.type);
			foreach (Node child in stash.GetChildren())
			{
				child.QueueFree();
			}
			OpenStash();
		}
	}
	public void OpenStash()
	{
		foreach(string s in stashInv)
		{
			int i = 1;
			InvetorySlot cell = CellScene.Instantiate<InvetorySlot>();
			cell.Setup(i, s);
			cell.CellClicked += OnStashCellClicked;
			stash.AddChild(cell);
			i++;
		}
	}
	private void OnStashCellClicked(int index, InvetorySlot cell)
	{
		selectedStash = cell;
		hasSelected = true;
		selected = cell.type;
		GD.Print(cell);
	}
	public void ResetSwaps()
	{
		swaps = maxSwaps;
	}
}
