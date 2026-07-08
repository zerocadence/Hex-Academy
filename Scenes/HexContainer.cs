using Godot;
using System;

public partial class HexContainer : Node3D
{
	private PackedScene hexScene;
	private Node3D hexInstance;
	private Node3D hexInstance2;
	private Node3D hexInstance3;
	private const float HEXSIZE = 0.5f; // outer radius of one hex
	private const float HEXWIDTH = 1.0f; // full width diameter of one hex
	private const float HEXHEIGHT = 0.732f * HEXSIZE; // full height diameter of one hex
	private const float HOR_DISTANCE = 1.5f;
	private const float VERT_DISTANCE = 0.5f;


	public override void _Ready()
	{
		hexScene = GD.Load<PackedScene>("res://Scenes/Hexagon.tscn"); 
		hexInstance = hexScene.Instantiate() as Node3D;
		hexInstance2 = hexScene.Instantiate() as Node3D;
		hexInstance3 = hexScene.Instantiate() as Node3D;
		AddChild(hexInstance);
		AddChild(hexInstance2);
		AddChild(hexInstance3);
		hexInstance.GlobalPosition = new Vector3(HOR_DISTANCE,0,0);
		hexInstance2.GlobalPosition = new Vector3(HOR_DISTANCE * 0.5f,0,-VERT_DISTANCE);
		hexInstance3.GlobalPosition = new Vector3(HOR_DISTANCE * 0.5f,0,VERT_DISTANCE);


	}

	public override void _Process(double delta)
	{
	}
}
