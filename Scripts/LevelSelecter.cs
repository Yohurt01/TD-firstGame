using Godot;

public partial class LevelSelecter : Node2D
{
	private int LevelCounts = 5;
	
	public override void _Ready()
	{
		foreach (Node n in GetChildren())
		{
			if (n is Button button && n.Name != "Back")
			{
				button.Pressed += () => OnLevelButtonPressed(button);
			}
		}

		Button backButton = GetNode<Button>("Back");
		backButton.Pressed += OnBackButtonPressed;
	}	

	private void OnBackButtonPressed()
	{
		GetTree().ChangeSceneToFile("res://Scene/main_menu.tscn");
	}
	
	private async void OnLevelButtonPressed(Button level)
	{
		await SceneTransition.Instance.ChangeSceneAsync($"res://Scene/Levels/{level.Name}.tscn");
	}
}
