using Godot;
using System;

public partial class Spawner : Node3D
{
    [Export]
    public PackedScene BoxScene { get; set; }

    int spawns = 100;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
        GD.Print("Spawner ready");
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    private void OnSpawnTimerTimeout()
    {
        if (spawns <= 0)
        {
            return;
        }
        spawns--;

        // Create a new instance of the Box scene.
        var box = BoxScene.Instantiate<Node3D>();
        var boxSpawnLocation = GetNode<CsgBox3D>("SpawnZone");
        Vector3 spawnLocation = new(GD.Randf(), GD.Randf(), GD.Randf());
        box.Position = spawnLocation * boxSpawnLocation.Size - boxSpawnLocation.Size/2;
        AddChild(box);
    }
}
