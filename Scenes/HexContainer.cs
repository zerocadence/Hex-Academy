using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Drawing;

public partial class HexContainer : Node3D
{
	private PackedScene hexScene;
	private Node3D hexInstance;
	private Node3D hexInstance2;
	private Node3D hexInstance3;
	private const float HEXSIZE = 0.5f; // outer radius of one hex
	private const float HEXWIDTH = 1.0f; // full width diameter of one hex
	private const float HEXHEIGHT = 0.732f; // full height diameter of one hex
	private const float HOR_DISTANCE = 1.5f; // horizontal space between hexes
	private const float VERT_DISTANCE = 0.5f; // vertical space between hexes
	private List<Node3D> hexList  = new List<Node3D>();


	public override void _Ready()
	{
		hexScene = GD.Load<PackedScene>("res://Scenes/Hexagon.tscn"); 

		
		
		int gridSize = 20;
		float qColumn = 1.0f;
		float rRow = 1.0f;
		for (int q = 0; q <= gridSize; q++);
		{
			for (int r = 0; r <= gridSize; r++)
			{
				qColumn = HEXSIZE + 1 - qColumn;
				rRow++;
				Node3D newHex = hexScene.Instantiate<Node3D>();
				AddChild(newHex);
				Vector2 hexCoords = HexToPixelConversion(qColumn, rRow);
				newHex.GlobalPosition = new Vector3(hexCoords.X, 0, hexCoords.Y);
			}
		}

		


	}

	public override void _Process(double delta)
	{
	}

	public Vector2I PixelToHexConversion(float X, float Y)
	{
		
		float Q = 0.0f;
		float R = 0.0f;
		float S = -Q - R;

		// invert scaling
		X = X / HEXSIZE;
		Y = Y / HEXSIZE;

		// Cartesian to Hex

		Q = ( 2.0f / 3.0f * X);
		R = ( -1.0f / 3.0f * X + Mathf.Sqrt(3.0f) / 3.0f * Y);
		S = -Q - R;

		// Here will will return the rounded version of the axial coordinates
		Vector3I rounded = CubeRound(Q, R, S);

		// axial only needs Q and R
		// -S is redundant once rounded
		return new Vector2I(rounded.X, rounded.Y);
		
		

		
	}

	public Vector2 HexToPixelConversion(float Q, float R)
	{
		float X = 0.0f;
		float Y = 0.0f;
		float S = -Q - R;

		// Round before calculation

		Vector3I rounded = CubeRound(Q, R, S);


		// Hex to Cartesian

		X = ( 3.0f / 2.0f * rounded.X );
		Y = ( Mathf.Sqrt(3) / 2 * rounded.X + Mathf.Sqrt(3) * rounded.Y);

		// Scale cartesian coordinates

		X = X * HEXSIZE;
		Y = Y * HEXSIZE;

		return new Vector2(X, Y);
	}

	public Vector3I CubeRound(float Q, float R, float S)
	{
		int Qi = Mathf.RoundToInt(Q);
		int Ri = Mathf.RoundToInt(R);
		int Si = Mathf.RoundToInt(S);

		float Q_diff = Mathf.Abs(Qi - Q);
		float R_diff = Mathf.Abs(Ri - R);
		float S_diff = Mathf.Abs(Si - S);

		// Whichever axis drifted the most gets recomputed from the other two
		// So Q + R + S = 0 stays true
		if (Q_diff > R_diff && Q_diff > S_diff)
		{
			Qi = -Ri - Si;
		}
		else if (R_diff > S_diff)
		{
			Ri = -Qi - Si;
		}
		else
		{
			Si = -Qi - Ri;
		}

		return new Vector3I(Qi,Ri,Si);
	}

	

	
}
