using Godot;
using System;

public partial class InvetorySlot : TextureButton
{
	public int index;
	string type;
	[Signal] public delegate void CellClickedEventHandler(int index);
	public override void _Ready()
	{
	}

	public override void _Process(double delta)
	{
	}

	public void Setup(int indexGive, string texture)
	{
		index = indexGive;
		TextureNormal = GD.Load<Texture2D>($"res://Sprites/{texture}");
	}
	public void OnPressed()
	{
		EmitSignal(SignalName.CellClicked, index);
	}
}
