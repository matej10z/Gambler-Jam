using Godot;
using System;

public partial class TextureButton : Godot.TextureButton
{
	AnimationPlayer anim;
	public override void _Ready()
	{
		anim = GetNode<AnimationPlayer>("ButtonAnim");
	}

	public override void _Process(double delta)
	{
		if (!IsHovered())
		{
			anim.Play("Idle");
		}
		else if (IsHovered() == true)
		{
			anim.Play("Hover");
		}
	}
}
