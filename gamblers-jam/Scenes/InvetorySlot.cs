using Godot;
using System;

public partial class InvetorySlot : TextureButton
{
	public int index;
	public string type;
	[Signal] public delegate void CellClickedEventHandler(int index, InvetorySlot thisI);
	public override void _Ready()
	{
		Pressed += OnPressed;
	}

	public override void _Process(double delta)
	{
	}

	public void Setup(int indexGive, string texture)
	{
		index = indexGive;
		TextureNormal = GD.Load<Texture2D>($"res://Sprites/{texture}.png");
		type = texture;
	}
	public void OnPressed()
	{
		EmitSignal(SignalName.CellClicked, index, this);
	}
}
