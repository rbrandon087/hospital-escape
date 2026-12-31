using Godot;
using System;

public partial class Keycard : Area2D
{
    bool playerNearby = false; // Track if the player is near the keycard

    Player player; // Reference to the player object

    private void OnPlayerEntered(Node2D body)
    {
        if (body is Player) // Check if the body that entered is the player
        {
            player = body as Player; // Store a reference to the player object
            playerNearby = true; // Set the flag to true when the player is nearby
        }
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
            player.HasKeycard = true; // Set the player's HasKeycard property to true
            GD.Print("Player picked up the keycard!");
            QueueFree(); // Remove the keycard from the scene
        }
    }
}
