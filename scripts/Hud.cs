using Godot;
using System;
using System.Linq;
using System.Runtime.CompilerServices;

public partial class Hud : CanvasLayer
{
    public class LevelCompletedBonus(Hud currentHUD)
    {
        private class BonusLabel
        {
            public double showTime;

            public Action<Hud, bool> onShow;
        }

        private Hud hud = currentHUD;
        private Timer timer;

        private BonusLabel[] showLabels = [
            new () { showTime = 0.25, onShow = (hud, visible) => {
                hud.GetNode<Label>("LevelCompletedPanel/BonusLabelContainer/LevelCompletedLabel").Visible = visible;
            } },
            new () { showTime = 0.5, onShow = (hud, visible) => {
                hud.GetNode<Label>("LevelCompletedPanel/BonusLabelContainer/DiamondCollectedLabel").Visible = visible;
                hud.GetNode<Label>("LevelCompletedPanel/BonusLabelContainer/DiamondCollectedLabel").Text = "diamomd collected: "+ RockfordStatusBag.DiamondCollected.ToString("000");    
            } },
            new () { showTime = 0.5, onShow = (hud, visible) => {
                hud.GetNode<Label>("LevelCompletedPanel/BonusLabelContainer/TimeBonusLabel").Visible = visible;
                hud.GetNode<Label>("LevelCompletedPanel/BonusLabelContainer/TimeBonusLabel").Text = "time bonus: "+ RockfordStatusBag.TimeLeft.ToString("000");    
            } },
            new () { showTime = 0.25, onShow = (hud, visible) => {
                hud.GetNode<Label>("LevelCompletedPanel/BonusLabelContainer/PressFireLabel").Visible = visible;
            } }
        ];
        private int showLabelIndex = 0;
        private Main mainController = null;

        public void InitAndShow(Main mc)
        {
            mainController = mc;
            showLabelIndex = 0;
            for (int i = 0; i < showLabels.Length; i++)
                showLabels[i].onShow(hud, false);
        }

        public void Update(double delta)
        {
            if (showLabelIndex >= showLabels.Length) {
                mainController.LevelCompletedPanelDone();
                return;
            }

            timer ??= new Timer(showLabels[showLabelIndex].showTime);

            if (timer.IsElapsed(delta))
            {
                showLabels[showLabelIndex].onShow(hud, true);
                timer.Reset(showLabels[showLabelIndex].showTime);

                showLabelIndex++;
            }
        }
    }

    private LevelCompletedBonus levelCompletedBonus = null;

    public void ShowLevelCompleted(Main mainController)
    {
        GetNode<PanelContainer>("LevelCompletedPanel").Visible = true;

        levelCompletedBonus = new(this);
        levelCompletedBonus.InitAndShow(mainController);
    }

    public void HideLevelCompleted()
    {
        GetNode<PanelContainer>("LevelCompletedPanel").Visible = false;
        levelCompletedBonus = null;
    }

    public void Update(double delta)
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

        levelCompletedBonus?.Update(delta);
    }
}
