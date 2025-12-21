using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

public static class RockfordStatusBag
{
    public static int Score;

    public static int TimeLeft;
    public static List<DoorController.Color> CollectedKeys = [];

    public static int TotalDiamonds;
    public static int DiamondCollected;

    private static double elapsed = 0.0;
    private static int secondsElapsed = 0;

    public static void Update(double delta)
    {
        elapsed += delta;
        if (elapsed >= 1.0)
        {
            elapsed = 0.0;
            secondsElapsed++;

            TimeLeft -= secondsElapsed;
        }
    }

    public static void Reset()
    {
        Score = 0;
        TotalDiamonds = 0;
        DiamondCollected = 0;

        elapsed = 0.0;
        secondsElapsed = 0;

        CollectedKeys = [];
    }
}