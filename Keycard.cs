using Godot;
using System;

public partial class Keycard : Area2D
{
    bool playerNearby = false;

    private void OnPlayerEntered(Node2D body)
    {
        playerNearby = true;
    }

    private void OnPlayerExited(Node2D body)
    {
        playerNearby = false;
    }

    public override void _Ready()
    {
         BodyEntered += OnPlayerEntered;
         BodyExited += OnPlayerExited;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (playerNearby && Input.IsActionJustPressed("Interact"))
        {
            // Handle keycard interaction
            QueueFree(); // Remove the keycard from the scene
        }
    }
}
