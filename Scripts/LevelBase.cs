using Godot;
using System;

public partial class LevelBase : Node
{
	
	public override void _Ready()
	{
		Button backButton = GetNode<Button>("Back");
		backButton.Pressed += OnBackButtonPressed;
	}

	private async void OnBackButtonPressed()
	{
		await SceneTransition.Instance.ChangeSceneAsync($"res://Scene/Level_selecter.tscn");
	}
}
