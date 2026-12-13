using Godot;
using System;

public partial class Spells : Node2D
{
	[Export]
	TextureButton spellA;
	[Export]
	TextureButton spellB;
	[Export]
	TextureButton spellC;
	[Export]
	Label Chips;
	public override void _Ready()
	{
		spellA.Visible = false;
		spellB.Visible = false;
		spellC.Visible = false;
		spellA.Pressed += APresssed;
	}
	public void Start()
	{
		
	}
	public void APresssed()
	{
		
	}
	public void BPresssed()
	{
		
	}
	public void CPresssed()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
