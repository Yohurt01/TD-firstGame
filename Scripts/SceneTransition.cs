using Godot;
using System.Threading.Tasks;

public partial class SceneTransition : CanvasLayer
{
	public static SceneTransition Instance { get; set; }
	
	private AnimationPlayer _animationPlayer;
	private ColorRect _colorRect;

	public override void _Ready()
	{
		Instance = this;
		_animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		_colorRect = GetNode<ColorRect>("ColorRect");
	}

	public async Task ChangeSceneAsync(string targetScenePath)
	{
		_colorRect.MouseFilter = Control.MouseFilterEnum.Stop;
		
		_animationPlayer.Play("fade_to_black");
		await ToSignal(_animationPlayer, AnimationPlayer.SignalName.AnimationFinished);
		
		GetNode<CanvasLayer>("/root/BackGround").Visible = !(GetNode<CanvasLayer>("/root/BackGround").Visible);
		GetTree().ChangeSceneToFile(targetScenePath);
		
		_animationPlayer.PlayBackwards("fade_to_black");
		await ToSignal(_animationPlayer, AnimationPlayer.SignalName.AnimationFinished);
		
		_colorRect.MouseFilter = Control.MouseFilterEnum.Ignore;
	}
}
