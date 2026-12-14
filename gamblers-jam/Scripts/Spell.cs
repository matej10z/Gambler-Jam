using Godot;
using System;

public partial class Spell : TextureButton
{
	public string type;
	public int cost;
	public override void _Ready()
	{
	}
	public void Create(string typeGive, int costGive)
	{
		type = typeGive;
		cost = costGive;
		TextureNormal = GD.Load<Texture2D>($"res://Sprites/{type}.png");
		TextureHover = GD.Load<Texture2D>($"res://Sprites/{type}Selected.png");
		Visible = true;
	}
	public override void _Process(double delta)
	{
	}
}
