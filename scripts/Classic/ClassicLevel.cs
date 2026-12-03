using System;
using System.Collections.Generic;
using Godot;

public class ClassicLevel : LevelGrid
{
    private int currentLevel = 1;

    private List<BaseGridObjectController> levelMapObjects = null;
    private LevelSettings currentLevelSettings;
    private Vector2I exitPosition;
    private bool exitUnlocked;

    public ClassicLevel(int startLevel, int widthSize, int heightSize) : base(widthSize, heightSize)
    {
        currentLevel = startLevel;
    }

    public void Build()
    {
        InitializeLevel(currentLevel);
    }

    private void InitializeLevel(int level, bool resetScore = true)
    {
        void spawMapEntity(string levelMap, int x, int y)
        {
            int index = y * WidthSize + x;
            char item = levelMap[index];
            Vector2 itemPosition = new(x, y);

            Console.WriteLine("{0}, {1}", item, itemPosition);

            if ((x == 19) && (y == 9))
                Console.Write("debug break");

            switch (item)
            {
                case 'W':
                    {
                        AddGridItem<MetalWall, BaseGridObjectController>(PackedSceneManager.MetalWallScene, ItemType.MetalWall, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
                        break;
                    }

                case 'w':
                    {
                        AddGridItem<StoneWall, BaseGridObjectController>(PackedSceneManager.StoneWallScene, ItemType.StoneWall, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
                        break;
                    }

                case '.':
                    {
                        AddGridItem<Mud1, BaseGridObjectController>(PackedSceneManager.MudScene, ItemType.Mud, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
                        break;
                    }

                case 'r':
                    {
                        AddGridItem<Rock, FallingObjectController>(PackedSceneManager.RockScene, ItemType.Rock, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
                        break;
                    }

                case 'd':
                    {
                        AddGridItem<Diamond, FallingObjectController>(PackedSceneManager.DiamondScene, ItemType.Diamond, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
                        break;
                    }

                case 'P':
                    {
                        exitPosition = new(x, y);
                        AddGridItem<MetalWall, BaseGridObjectController>(PackedSceneManager.MetalWallScene, ItemType.MetalWall, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
                        break;
                    }

                case 'X':
                    {
                        rockfordObject = AddGridItem<Rockford, RockfordController>(PackedSceneManager.RockfordScene, ItemType.Rockford, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
                        mainController.AttachCameraToEntity(rockfordObject.NodeObject);
                        break;
                    }

                case 'q':
                    {
                        AddGridItem<EnemySquare, EnemySquareController>(PackedSceneManager.EnemySquareScene, ItemType.EnemySquare, new(x * Global.SPRITE_WIDTH, x * Global.SPRITE_HEIGHT), new(x, y));
                        break;
                    }

                case 'B':
                    {
                        AddGridItem<EnemyButterfly, EnemySquareController>(PackedSceneManager.EnemyButterflyScene, ItemType.EnemyButterfly, new(x * Global.SPRITE_WIDTH, x * Global.SPRITE_HEIGHT), new(x, y));
                        break;
                    }

                case 'A':
                    {
                        AddGridItem<Amoeba, AmoebaController>(PackedSceneManager.AmoebaScene, ItemType.Amoeba, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
                        break;
                    }

                case ' ':
                default:
                    {
                        AddEmptyItem(new(x, y));
                        break;
                    }

            }
        }

        InitilizeLevelGrid();

        string levelMap = mainController.UseTestLevel ? LevelMaps.GetTestLevelMap() : LevelMaps.GetLevelMap(level);
        currentLevelSettings = mainController.UseTestLevel ? LevelMaps.GetTestLevelSettings() : LevelMaps.GetLevelSettings(level);
        levelMapObjects = new List<BaseGridObjectController>(WidthSize * HeightSize);

        exitUnlocked = false;

        RockfordStatusBag.Initialize(currentLevelSettings, resetScore);

        for (int y = 0; y < HeightSize; y++)
        {
            for (int x = 0; x < WidthSize; x++)
            {
                spawMapEntity(levelMap, x, y);
            }
        }
    }

    private void UnlockExit()
    {
        mainController.PlayAudio("KeyAudio");

        exitUnlocked = true;
        RemoveGridItem(exitPosition);
        AddGridItem<ExitDoor, BaseGridObjectController>(PackedSceneManager.ExitDoorScene, ItemType.ExitDoor, new(exitPosition.X * Global.SPRITE_WIDTH, exitPosition.Y * Global.SPRITE_HEIGHT), exitPosition);
    }
    public void NextLevel()
    {
        Shutdown();
        InitializeLevel(++currentLevel, false);
    }

    public void Shutdown()
    {
        rockfordObject?.Dead();
        rockfordObject = null;

        RemoveAllGridObjects();
    }

    public override void ProcessGameObjects(double delta)
    {
        base.ProcessGameObjects(delta);
        if (RockfordStatusBag.LevelCompleted && !exitUnlocked)
            UnlockExit();
    }
}