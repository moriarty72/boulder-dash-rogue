using Godot;
using System;

public partial class TreasureChest : Area2D
{
    private AnimatedSprite2D animatedSprite2D;

    public TreasureChest()
    {
    
    }

    public void Open()
    {
        animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        animatedSprite2D.Play("open");
    }
}