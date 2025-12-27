using System;
using System.Collections.Generic;

public class ClassicLevel : LevelGrid
{
    private int currentLevel = 0;

    private List<BaseGridObjectController> levelMapObjects = null;
    private LevelSettings currentLevelSettings;

    public ClassicLevel(int widthSize, int heightSize) : base(widthSize, heightSize)
    {

    }

    public void Build()
    {
        InitilizeLevelGrid();
        InitializeLevel(currentLevel);
    }

    private void InitializeLevel(int level)
    {
        void spawMapEntity(string levelMap, int x, int y)
        {
            int index = y * WidthSize + x;
            char item = levelMap[index];

            Console.Write(item);

            switch (item)
            {
                case 'W':
                case 'w':
                    {
                        AddGridItem<MetalWall, BaseGridObjectController>(PackedSceneManager.MetalWallScene, ItemType.MetalWall, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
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
                        AddGridItem<MetalWall, BaseGridObjectController>(PackedSceneManager.MetalWallScene, ItemType.MetalWall, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
                        break;
                    }

                case 'X':
                    {
                        rockfordObject = AddGridItem<Rockford, RockfordController>(PackedSceneManager.RockfordScene, ItemType.Rockford, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
                        mainController.AttachCameraToEntity(rockfordObject.NodeObject);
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

        string levelMap = LevelMaps.GetLevelMap(level);
        currentLevelSettings = LevelMaps.GetLevelSettings(level);
        levelMapObjects = new List<BaseGridObjectController>(WidthSize * HeightSize);

        RockfordStatusBag.Initialize(currentLevelSettings);

        for (int x = 0; x < WidthSize; x++)
        {
            for (int y = 0; y < HeightSize; y++)
            {
                spawMapEntity(levelMap, x, y);
            }
        }
    }

    public void Shutdown()
    {
        if (rockfordObject != null)
        {
            rockfordObject.Dead();
            rockfordObject = null;
        }

        RemoveAllGridObjects();
    }

    public override void ProcessGameObjects(double delta)
    {
        base.ProcessGameObjects(delta);


    }
}