using Godot;
using System;

public partial class BackGround : Parallax2D
{
	[Export]
	public float ScrollSpeed_x = 10.0f;
	[Export]
	public float ScrollSpeed_y = 10.0f;
	
	public override void _Process(double delta)
	{
		Node scene = GetTree().CurrentScene;
		if (scene == null)
			return;
		if (scene.Name == "Main menu")
		{
			if (ScrollOffset.Y >= 0)
				ScrollOffset -= new Vector2(ScrollSpeed_x * (float)delta, ScrollSpeed_y * (float)delta * 2);
			else
				ScrollOffset -= new Vector2(ScrollSpeed_x * (float)delta, 0);
		}
		else if (scene.Name == "LevelSelecter")
		{
			if (ScrollOffset.Y <= 150)
				ScrollOffset -= new Vector2(ScrollSpeed_x * (float)delta, -ScrollSpeed_y * (float)delta * 2);
			else
				ScrollOffset -= new Vector2(ScrollSpeed_x * (float)delta, 0);
		}
	}
}
