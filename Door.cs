using Godot;
using System;

public partial class Door : StaticBody2D
{
    bool playerNearby = false; // Track if the player is near the door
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
        playerNearby = false; // Set the flag to false when the player leaves the area
    }
    public override void _Ready()
    {
        Area2D sensor = GetNode<Area2D>("Sensor"); // Get the Area2D node named "Sensor"
        sensor.BodyEntered += OnPlayerEntered; // Connect the BodyEntered signal to the OnPlayerEntered method
        sensor.BodyExited += OnPlayerExited; // Connect the BodyExited signal to the OnPlayerExited method
    }
    public override void _PhysicsProcess(double delta)
    {
        if (playerNearby && Input.IsActionJustPressed("Interact") && player.HasKeycard)// Check if the player is nearby, presses the interact button, and has a keycard
        {
            QueueFree(); // Remove the door from the scene when the player interacts with it and has a keycard
        }
    }
}
