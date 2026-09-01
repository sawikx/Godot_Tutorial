using Godot;
using System;

public partial class ScoreLabel : Label
{
	private int _score = 0;

	public int combo = 0;

	public void OnMobSquashed()
	{		
		
		if (combo > 1)
		{
			_score += combo;
		}
		else
		{
			_score += 1;
		}
		Text = $"Score: {_score}";
		GD.Print(_score);
	}
}
