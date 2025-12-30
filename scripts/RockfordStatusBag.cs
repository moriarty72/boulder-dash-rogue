using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;

public static class RockfordStatusBag
{
    public static int Score;

    public static int TimeLeft;
    public static List<DoorController.Color> CollectedKeys = [];

    public static int DiamondsNeeded;
    public static int DiamondsPoint;
    public static int DiamondCollected;

    private static double elapsed = 0.0;
    private static LevelSettings currentLevelSettings;

    public static bool LevelCompleted;

    public static void Update(double delta)
    {
        elapsed += delta;
        if (elapsed >= 1.0)
        {
            elapsed = 0.0;
            TimeLeft -= 1;
        }
    }

    public static void Initialize(LevelSettings levelSettings, bool resetScore)
    {
        currentLevelSettings = levelSettings;

        DiamondsNeeded = levelSettings.diamondsNeeded;
        DiamondsPoint = levelSettings.diamondPoints;
        DiamondCollected = 0;
        TimeLeft =  levelSettings.caveTime;

        LevelCompleted = false;

        elapsed = 0.0;
        if (resetScore)
            Score = 0;
        
        CollectedKeys = [];
    }

    public static void CollectDiamond()
    {
        DiamondCollected++;
        
        LevelCompleted = DiamondCollected >= currentLevelSettings.diamondsNeeded;
        DiamondsPoint = LevelCompleted ? currentLevelSettings.diamondExtraPoints : currentLevelSettings.diamondPoints;
        Score += DiamondsPoint;
    }

    public static void LevelCompleteReward()
    {
        Score += TimeLeft;
    }
}