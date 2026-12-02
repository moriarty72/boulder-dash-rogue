using System.Collections.Generic;
using Godot;

public class LevelGrid(int widthSize, int heightSize)
{
    private readonly int widthSize = widthSize;
    private readonly int heightSize = heightSize;

    public int WidthSize { get { return widthSize; } }
    public int HeightSize { get { return heightSize; } }

    protected List<BaseGridObjectController> roomMapObjects = null;

    protected Main mainController = null;

    protected BaseGridObjectController rockfordObject;


    public void SetMainController(Main mainController)
    {
        this.mainController = mainController;
    }

    #region Grid Item management
    protected void InitilizeLevelGrid()
    {
        roomMapObjects = new List<BaseGridObjectController>(WidthSize * HeightSize);
        for (int i = 0; i < WidthSize * HeightSize; i++)
            roomMapObjects.Add(null);
    }

    private int GetGridIndex(int x, int y)
    {
        int index = x + y * WidthSize;
        return index;
    }

    public BaseGridObjectController AddGridItem<T, K>(PackedScene packedScene, ItemType itemType, Vector2 worldPosition, Vector2I gridPosition) where T : Node2D where K : BaseGridObjectController, new()
    {
        K bgo = new();
        bgo.Initialize<T>(mainController, packedScene, itemType, worldPosition, gridPosition);

        int index = GetGridIndex(gridPosition.X, gridPosition.Y);
        roomMapObjects[index] = bgo;

        return bgo;
    }

    public void ReplaceGridItem(int x, int y, ItemType newItemType)
    {
        if (newItemType == ItemType.Amoeba)
        {
            RemoveGridItem(new(x, y));
            AddGridItem<Amoeba, AmoebaController>(PackedSceneManager.AmoebaScene, ItemType.Amoeba, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
        }
        else if (newItemType == ItemType.Rock)
        {
            RemoveGridItem(new(x, y));
            AddGridItem<Rock, FallingObjectController>(PackedSceneManager.RockScene, ItemType.Rock, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
        }
        else if (newItemType == ItemType.Diamond)
        {
            RemoveGridItem(new(x, y));
            AddGridItem<Diamond, FallingObjectController>(PackedSceneManager.DiamondScene, ItemType.Diamond, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
        }
    }

    private void UpdateGridItem(Vector2I position, BaseGridObjectController bgo)
    {
        RemoveGridItem(new(position.X, position.Y));

        int index = GetGridIndex(position.X, position.Y);
        roomMapObjects[index] = bgo;
    }

    private void SetGridItem(Vector2I position, BaseGridObjectController bgo)
    {
        int index = GetGridIndex(position.X, position.Y);
        roomMapObjects[index] = bgo;
    }

    public void RemoveGridItem(Vector2I position)
    {
        int index = GetGridIndex(position.X, position.Y);
        if (index >= roomMapObjects.Count)
            GD.Print("ERROR RemoveGridItem: index out of bounds");
        else
            roomMapObjects[index]?.Dead();
    }

    public void AddEmptyItem(Vector2I position)
    {
        int index = GetGridIndex(position.X, position.Y);
        roomMapObjects[index] = new BaseGridObjectController() { Type = ItemType.None };
    }

    public void KillGridItem(Vector2I position)
    {
        int index = GetGridIndex(position.X, position.Y);
        roomMapObjects[index] = null;
    }

    public BaseGridObjectController GetGridItem(int x, int y)
    {
        int index = GetGridIndex(x, y);
        if (index > roomMapObjects.Count)
        {
            GD.Print("ERROR GetGridItem: index out of bounds");
            return null;
        }
        else
            return roomMapObjects[index];
    }

    public void SwapGridItems(Vector2I prevPosition, Vector2I newPosition, bool replaceNext)
    {
        int prevIndex = GetGridIndex(prevPosition.X, prevPosition.Y);
        int nextIndex = GetGridIndex(newPosition.X, newPosition.Y);

        BaseGridObjectController prevGridItem = roomMapObjects[prevIndex];
        BaseGridObjectController nextGridItem = roomMapObjects[nextIndex];

        if (replaceNext)
        {
            nextGridItem.Dead();
            roomMapObjects[prevIndex] = nextGridItem;
            roomMapObjects[nextIndex] = prevGridItem;
        }
        else
        {
            roomMapObjects[prevIndex] = nextGridItem;
            roomMapObjects[nextIndex] = prevGridItem;
        }
    }

    public void RemoveGridObject(BaseGridObjectController baseGridObject)
    {
        int index = roomMapObjects.IndexOf(baseGridObject);
        roomMapObjects[index]?.Dead();
    }

    public void RemoveAllGridObjects()
    {
        for (int index = 0; index < roomMapObjects.Count; index++)
        {
            if (roomMapObjects[index] != null)
                roomMapObjects[index].Dead();
        }
        roomMapObjects = [];
    }

    #endregion

    public bool SpawnExplosion(Vector2I position, bool isButteflyDead)
    {
        bool isRockfordKilled = false;
        for (int x = position.X - 1; x < position.X + 2; x++)
        {
            for (int y = position.Y - 1; y < position.Y + 2; y++)
            {
                BaseGridObjectController gridItem = GetGridItem(x, y);

                isRockfordKilled |= gridItem.Type == ItemType.Rockford;
                if (gridItem.Type != ItemType.MetalWall)
                {
                    RemoveGridItem(new(x, y));
                    if (isButteflyDead)
                    {
                        BaseGridObjectController bgo = AddGridItem<Diamond, FallingObjectController>(PackedSceneManager.DiamondScene, ItemType.Diamond, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
                    }
                    else
                    {
                        BaseGridObjectController bgo = AddGridItem<Explosion, BaseGridObjectController>(PackedSceneManager.ExplosionScene, ItemType.Explosion, new(x * Global.SPRITE_WIDTH, y * Global.SPRITE_HEIGHT), new(x, y));
                        (bgo.NodeObject as Explosion).AnimationEnd += () =>
                        {
                            RemoveGridObject(bgo);
                        };
                    }
                }
            }
        }

        return isRockfordKilled;
    }
    public Vector2I GetRockfordPosition()
    {
        return rockfordObject.GridPosition;
    }

    private bool CheckEnemyRockfordCollision(Vector2I enemyPosition)
    {
        if (mainController.CheatMode)
            return false;

        Vector2I rockfordPosition = rockfordObject.GridPosition;
        if (((((enemyPosition.X + 1) == rockfordPosition.X) || ((enemyPosition.X - 1) == rockfordPosition.X)) && (enemyPosition.Y == rockfordPosition.Y)) ||
            ((((enemyPosition.Y + 1) == rockfordPosition.Y) || ((enemyPosition.Y - 1) == rockfordPosition.Y)) && (enemyPosition.X == rockfordPosition.X)))
            return true;

        return false;
    }

    public virtual void ProcessGameObjects(double delta)
    {
        List<BaseGridObjectController> enemies = roomMapObjects.FindAll(obj => (obj != null) && ((obj.Type == ItemType.EnemyButterfly) || (obj.Type == ItemType.EnemySquare)));
        if (enemies.Count > 0)
        {
            var collisionEnemy = enemies.Find(obj => CheckEnemyRockfordCollision(obj.GridPosition));
            if (collisionEnemy != null)
            {
                collisionEnemy.Dead();
                mainController.SpawnExplosion(collisionEnemy.GridPosition, true, false);
            }
        }

        for (int i = 0; i < WidthSize * HeightSize; i++)
        {
            if (roomMapObjects.Count > 0)
                roomMapObjects[i]?.ProcessAndUpdate(delta);
        }
    }
}