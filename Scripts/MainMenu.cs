using Godot;
using System;

public partial class MainMenu : Node2D
{
	public override void _Ready()
	{
		Button playButton = GetNode<Button>("Play");
		playButton.Pressed += OnPlayPressed;
		
		Button quitButton = GetNode<Button>("Quit");
		quitButton.Pressed += OnQuitPressed;
	}

	private void OnPlayPressed()
	{
		GetTree().ChangeSceneToFile("res://Scene/Level_selecter.tscn");
	}

	private void OnQuitPressed()
	{
		GetTree().Quit();
	}
}
