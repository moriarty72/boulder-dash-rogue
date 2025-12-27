using Godot;
using System;
using System.Linq;
using System.Runtime.CompilerServices;

public partial class Hud : CanvasLayer
{
    public void Update()
    {
        GetNode<Label>("InfoContainer/Score").Text = RockfordStatusBag.Score.ToString("000000");
        GetNode<Label>("InfoContainer/Timer").Text = RockfordStatusBag.TimeLeft.ToString("000");
        GetNode<Label>("InfoContainer/DiamondNeeded").Text = RockfordStatusBag.DiamondsNeeded.ToString("00");
        GetNode<Label>("InfoContainer/DiamondPoint").Text = RockfordStatusBag.DiamondsPoint.ToString("00");
        GetNode<Label>("InfoContainer/DiamondCollected").Text = RockfordStatusBag.DiamondCollected.ToString("00");

        GetNode<Label>("InfoContainer/DiamondNeeded").Visible = !RockfordStatusBag.LevelCompleted;
        GetNode<HBoxContainer>("InfoContainer/LevelDone").Visible = RockfordStatusBag.LevelCompleted;

        string[] keysName = ["Blue", "Green", "Red", "Silver", "Yellow"];
        keysName.ToList().ForEach(keyColor =>
        {
            var keyNode = GetNode<TextureRect>("KeyContainer/" + keyColor);
            if (keyNode != null)
                keyNode.Visible = RockfordStatusBag.CollectedKeys.Exists(key => key.ToString() == keyColor);
        });
    }
}
