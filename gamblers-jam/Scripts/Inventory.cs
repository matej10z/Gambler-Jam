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
	int ib;
	public List<string> stashInv = new List<string>(){};
	List<string> slotInv = new List<string>();
	List<string> tempSlotInv = new List<string>();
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
		ib = 0;
		tempSlotInv.Clear();
		swapsText.Visible = false;
		foreach (InvetorySlot child in stash.GetChildren())
		{
			child.QueueFree();
		}
		foreach (InvetorySlot child in wheels.GetChildren())
		{
			ib++;
			tempSlotInv.Add(child.type);
			if (ib == 4)
			{
				slotMachine.LoadWheel(tempSlotInv, "1");
				tempSlotInv.Clear();
			}
			else if (ib == 8)
			{
				slotMachine.LoadWheel(tempSlotInv, "2");
				tempSlotInv.Clear();
			}
			else if (ib == 12)
			{
				slotMachine.LoadWheel(tempSlotInv, "3");
				tempSlotInv.Clear();
			}
			child.QueueFree();
		}
		inventoryOpened = false;
	}
	private void OnCellClicked(int index, InvetorySlot cell)
	{
		if (hasSelected == true && swaps != 0)
		{
			
			selected = cell.type;
			hasSelected = false;
			if (cell.type != "Blank")
			{
				slotInv[cell.index - 1] = selectedStash.type;
				cell.type = selectedStash.type;
				selectedStash.type = selected;
				stashInv.Remove(selectedStash.type);
				stashInv.Add(selected);
				//selectedStash.type = selected;
			}
			else
			{
				slotInv[cell.index - 1] = selectedStash.type;
				cell.type = selectedStash.type;
				stashInv.Remove(selectedStash.type);
				selectedStash.QueueFree();
			}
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
	}
	public void ResetSwaps()
	{
		swaps = maxSwaps;
	}
}
