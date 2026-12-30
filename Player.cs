// Bring in Godot's tools (nodes, input, Vector2, etc.)
using Godot;
// Bring in general C# tools
using System;

// Player is my blueprint for the player.
// ": CharacterBody2D" = Player IS A CharacterBody2D,
// so it already knows how to move and collide (inheritance).
// "partial" = Godot adds some hidden code to this class. Nothing for me to do.
public partial class Player : CharacterBody2D
{
    const float Speed = 200f; // How fast the player will move (pixels/sec)
    // _PhysicsProcess runs about 60 times a second, so movement goes here.
    // public   = Godot is allowed to call it
    // override = replace CharacterBody2D's empty version with mine
    // void     = it doesn't give anything back, it just does stuff
    // delta    = seconds since the last frame (about 0.016).
    //            "double" = a number with decimals.
    //            Used so speed is the same on fast and slow computers.
    public override void _PhysicsProcess(double delta)
    {
        // movement code goes here
        Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        // direction is a Vector2 that points in the direction we want to move.
        Velocity = direction * Speed; // Velocity is a built-in variable that CharacterBody2D uses to move and collide.
        MoveAndSlide(); // Move the player in the direction of Velocity while sliding along walls.
    }

    public bool HasKeycard = false; // Track if the player has the keycard. This is public so other scripts can check it.
}