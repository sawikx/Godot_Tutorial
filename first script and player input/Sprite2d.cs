using Godot;
using System;

public partial class Sprite2d : Sprite2D
{		
	
	[Signal]
	public delegate void HealthDepletedEventHandler();

	private int _speed = 400;
	private float _angularSpeed = Mathf.Pi;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var timer = GetNode<Timer>("BlinkingTimer");
		timer.Timeout += OnTimerTimeout;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	/*public override void _Process(double delta)
	{
		var direction = 0;
		if(Input.IsActionPressed("ui_left") && Input.IsActionPressed("ui_right")){
			direction = 0;
		}
		else if (Input.IsActionPressed("ui_left") ){
			direction = -1;
			}
		else if(Input.IsActionPressed("ui_right")){
			direction = 1;
			}
		Rotation += _angularSpeed * direction * (float)delta;
		
		//var velocity = Vector2.Up.Rotated(Rotation) * _speed;		
		var velocity = Vector2.Zero;
		if(Input.IsActionPressed("ui_up") && Input.IsActionPressed("ui_down")){
			velocity = Vector2.Zero;
		}
		else if (Input.IsActionPressed("ui_up"))
		{
			velocity = Vector2.Up.Rotated(Rotation) * _speed;
		}
		else if(Input.IsActionPressed("ui_down")){
			velocity = Vector2.Down.Rotated(Rotation) * _speed;
		}

		Position += velocity * (float)delta;
	}
	*/
	// We also specified this function name in PascalCase in the editor's connection window.

public override void _Process(double delta)
	{
		Rotation += _angularSpeed * (float)delta;
		var velocity = Vector2.Up.Rotated(Rotation) * _speed;
		Position += velocity * (float)delta;
	}

private void _on_button_pressed()
{
	SetProcess(!IsProcessing());
}

private void OnTimerTimeout()
{
	Visible = !Visible;
}
}
