using Godot;
using System;
using System.Linq;
using System.Runtime.CompilerServices;

public partial class Hud : CanvasLayer
{
    public void Update()
    {
        GetNode<Label>("InfoContainer/Score").Text = RockfordStatusBag.Score.ToString("000000");

        string[] keysName = ["Blue", "Green", "Red", "Silver", "Yellow"];
        keysName.ToList().ForEach(keyColor =>
        {
            var keyNode = GetNode<TextureRect>("KeyContainer/" + keyColor);
            if (keyNode != null)
                keyNode.Visible = RockfordStatusBag.CollectedKeys.Exists(key => key.ToString() == keyColor);
        });
    }
}
