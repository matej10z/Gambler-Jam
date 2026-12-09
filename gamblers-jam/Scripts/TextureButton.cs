using Godot;
using System;

public partial class TextureButton : Godot.TextureButton
{
	AnimationPlayer anim;
	SlotMachine slotMachine;
	public override void _Ready()
	{
		anim = GetNode<AnimationPlayer>("ButtonAnim");
		slotMachine = GetParent<SlotMachine>();
	}

	public override void _Process(double delta)
	{
		if (!IsHovered() || slotMachine.CanIHover() == false)
		{
			anim.Play("Idle");
		}
		else if (IsHovered() == true)
		{
			bool canHover = slotMachine.CanIHover();
			if (canHover == true)
			{
				anim.Play("Hover");
				//GD.Print(slotMachine.Call("CanIHover"));
				//GD.Print(Convert.ToBoolean(slotMachine.Call("CanIHover")));
			}
			
		}
	}
}
