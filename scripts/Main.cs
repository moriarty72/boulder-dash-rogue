using Godot;
using ProceduralDungeon.Level;
using System;
using System.Collections.Generic;
using System.Linq;
using static BaseGridObjectController;
using static FallingObjectController;
using static RockfordController;

public partial class Main : Node
{
    // Resolution Refs:
    // window res: 1280x768
    // sprite size: 64x64
    // grid tile size: 20x12
    /*
    public const int GRID_WIDTH = 20;
    public const int GRID_HEIGHT = 12;
    */

    private class ChangeRoomContext
    {
        public DungeonRoomConnection dungeonRoomConnection;
        public DungeonRoom.Connection connectionSide;
    }

    [Export]
    public bool UseTestLevel = false;

    [Export]
    public bool CheatMode = false;

    [Export]
    public bool FreezeMode = false;

    [Export]
    public int ClassicStartLevel = 0;

    [Export]
    public double disableInputDelay = 1.0;

    [Export]
    public Vector2I testLevelGridSize = new(20, 12);

    [Export]
    public Vector2I rockfordSpawnPosition = new(1, 1);

    [Export]
    public int rockCount = 10;

    [Export]
    public int diamondPerColumn = 10;

    [Export]
    public int enemyCount = 4;

    public enum UserEvent
    {
        ueNone = 0,
        ueLeft = 1,
        ueRight = 2,
        ueUp = 4,
        ueDown = 8,
        ueFire = 16
    }

    private enum GameState
    {
        gsBoot,
        gsInitialize,
        gsFading,
        gsTitle,
        gsPlay,
        gsChangeRoom,
        gsRockfordDead,
        gsTimeout,
        gsGameOver,
        gsGameOverPressFire,
        gsLevelDone,
        gsLevelBonus,
        gsLevelDonePressFire
    }

    private enum GameMode
    {
        gmClassic,
        gmDungeon
    }

    private UserEvent currentUserEvent = UserEvent.ueNone;

    private Queue<UserEvent> eventQueue = new Queue<UserEvent>();
    private double disableInputDelayTime = 0;
    private double idleInputDelayTime = 0;

    private bool inputEnabled = true;
    private GameState gameState = GameState.gsBoot;

    // dungeon management
    [Export]
    public int roomGridWidth;
    [Export]
    public int roomGridHeight;
    [Export]
    public int roomCount;
    [Export]
    public int seed;
    [Export]
    public int deepLevel;
    [Export]
    public int minRoomWidthSize;
    [Export]
    public int minRoomHeightSize;
    [Export]
    public int maxRoomWidthSize;
    [Export]
    public int maxRoomHeightSize;

    private DungeonLevel dungeonLevel;
    private DungeonRoom dungeonRoom = null;
    private DungeonRoomConnection roomConnection;
    private DungeonRoom.Connection rommConnectionSide;
    private int playerKeyLevel = 0;

    private ClassicLevel classicLevel = null;

    // public DungeonRoom CurrentRoom { get { return dungeonRoom; } }

    private Timer gameOverTimer;
    private Timer menuGameSelectionTimer;
    private GameState postFadeState;
    private Tween fadeTween;

    private ChangeRoomContext changeRoomContext;

    private GameMode currentGameMode = GameMode.gmClassic;

    private const int CLASSIC_LEVEL_WIDTH = 40;
    private const int CLASSIC_LEVEL_HEIGHT = 22;

    public override void _Ready()
    {

    }

    private void InitTestLevel()
    {
        dungeonRoom = new DungeonRoom(0, testLevelGridSize.X, testLevelGridSize.Y, new Random(seed), true);
        dungeonRoom.Activate(this, DungeonRoom.Connection.Max);
    }

    private void InitializeDungeon()
    {
        dungeonLevel = new DungeonLevel(roomGridWidth, roomGridHeight, roomCount, seed, deepLevel, minRoomWidthSize, minRoomHeightSize, maxRoomWidthSize, maxRoomHeightSize);
        dungeonLevel.Build();

        dungeonRoom = dungeonLevel.StartingRoom;
        dungeonRoom.Activate(this, DungeonRoom.Connection.Max);
    }

    private void InitiaizeClassic()
    {
        classicLevel = new ClassicLevel(ClassicStartLevel, CLASSIC_LEVEL_WIDTH, CLASSIC_LEVEL_HEIGHT);
        classicLevel.SetMainController(this);
        classicLevel.Build();
    }

    private void UpdateHUD(double delta)
    {
        Hud hud = GetNode<CanvasLayer>("HUD") as Hud;
        hud.Update(delta);

        if (gameState == GameState.gsGameOver)
            GetNode<Label>("HUD/GameOverLabel").Visible = true;
        else if (gameState == GameState.gsGameOverPressFire)
            GetNode<Label>("HUD/GameOverPressFireLabel").Visible = true;
        else if (gameState == GameState.gsTimeout)
            GetNode<Label>("HUD/TimeoutLabel").Visible = true;
        else
        {
            GetNode<Label>("HUD/GameOverLabel").Visible = false;
            GetNode<Label>("HUD/TimeoutLabel").Visible = false;
            GetNode<Label>("HUD/GameOverPressFireLabel").Visible = false;
        }
    }

    public UserEvent GetInputEvent(double delta)
    {
        return currentUserEvent;
    }

    private void DisableInput(double delay)
    {
        inputEnabled = false;
        disableInputDelay = delay;
        eventQueue.Clear();
    }

    public void AttachCameraToEntity(Node2D entity)
    {
        Camera2D camera2D = GetNode<Camera2D>("Game/Camera2D");

        camera2D.LimitTop = camera2D.LimitLeft = 0;

        if (currentGameMode == GameMode.gmClassic)
        {
            camera2D.LimitRight = classicLevel.WidthSize * Global.SPRITE_WIDTH;
            camera2D.LimitBottom = classicLevel.HeightSize * Global.SPRITE_HEIGHT;
        }
        else
        {
            camera2D.LimitRight = dungeonRoom.WidthSize * Global.SPRITE_WIDTH;
            camera2D.LimitBottom = dungeonRoom.HeightSize * Global.SPRITE_HEIGHT;
        }

        RemoteTransform2D remoteTransform2D = new()
        {
            RemotePath = camera2D.GetPath()
        };
        entity.AddChild(remoteTransform2D);
    }

    public void PlayAudio(string audioName)
    {
        GetNode<AudioStreamPlayer2D>("Game/Camera2D/" + audioName)?.Play();
    }

    public void StopAudio(string audioName)
    {
        GetNode<AudioStreamPlayer2D>("Game/Camera2D/" + audioName)?.Stop();
    }

    public void SpawnExplosion(Vector2I position, bool isRockfordDead, bool isButteflyDead)
    {
        bool rockfordKilled = (currentGameMode == GameMode.gmClassic) ? classicLevel.SpawnExplosion(position, isButteflyDead) : dungeonRoom.SpawnExplosion(position, isButteflyDead);

        if (isRockfordDead || rockfordKilled)
            gameState = GameState.gsRockfordDead;

        GetNode<AudioStreamPlayer2D>("Game/Camera2D/ExplosionAudio").Play();
    }

    public void LevelCompleted()
    {
        gameState = GameState.gsLevelDone;
        GetNode<AudioStreamPlayer2D>("Game/Camera2D/LevelCompleteAudio").Play();
    }

    public void LevelCompletedPanelDone()
    {
        RockfordStatusBag.LevelCompleteReward();
        gameState = GameState.gsLevelDonePressFire;
    }

    private void Fade(float value, double duration, Action finishAction)
    {
        GetNode<CanvasLayer>("Overlay").Visible = true;

        if (fadeTween == null)
        {
            gameState = GameState.gsFading;

            fadeTween = GetTree().CreateTween();

            fadeTween.TweenProperty(GetNode<ColorRect>("Overlay/Fade"), "modulate:a", value, duration);
            fadeTween.Finished += () =>
            {
                fadeTween.Stop();
                fadeTween = null;

                finishAction?.Invoke();
            };
        }
    }

    private void GameLoopManagement(double delta)
    {
        void toggleStartModeMenu(bool classicChoosed)
        {
            if (classicChoosed)
            {
                currentGameMode = GameMode.gmClassic;
                GetNode<Label>("Title/StartMenu/Classic").AddThemeColorOverride("font_color", new Color("483AAA"));
                GetNode<Label>("Title/StartMenu/Dungeon").AddThemeColorOverride("font_color", new Color("FFFFFF"));
            }
            else
            {
                currentGameMode = GameMode.gmDungeon;
                GetNode<Label>("Title/StartMenu/Classic").AddThemeColorOverride("font_color", new Color("FFFFFF"));
                GetNode<Label>("Title/StartMenu/Dungeon").AddThemeColorOverride("font_color", new Color("483AAA"));
            }
        }

        void InitializeLevel()
        {
            if (currentGameMode == GameMode.gmClassic)
                InitiaizeClassic();
            else
                InitializeDungeon();
        }

        void ProcessLevel(double delta)
        {
            if (currentGameMode == GameMode.gmClassic)
                classicLevel.ProcessGameObjects(delta);
            else
                dungeonRoom.ProcessGameObjects(delta);
        }

        void ShutdownLevel()
        {
            if (currentGameMode == GameMode.gmClassic)
                classicLevel.Shutdown();
            else
            {
                dungeonRoom.Shutdown();
                dungeonLevel = null;
            }
        }

        switch (gameState)
        {
            case GameState.gsBoot:
                {
                    GetNode<Node2D>("Game").Visible = false;
                    GetNode<CanvasLayer>("HUD").Visible = false;
                    GetNode<PanelContainer>("HUD/LevelCompletedPanel").Visible = false;

                    GetNode<CanvasLayer>("Title").Visible = true;
                    GetNode<CanvasLayer>("Shader").Visible = true;

                    Fade(0, 0.8, () => gameState = GameState.gsTitle);

                    toggleStartModeMenu(true);

                    PlayAudio("MainTheme");
                    break;
                }

            case GameState.gsFading:
                {
                    break;
                }

            case GameState.gsTitle:
                {
                    UserEvent userEvent = GetInputEvent(delta);
                    if ((userEvent == UserEvent.ueUp) || (userEvent == UserEvent.ueDown))
                    {
                        toggleStartModeMenu(userEvent == UserEvent.ueDown);
                    }
                    else if (userEvent == UserEvent.ueFire)
                    {
                        Fade(1, 0.8, () =>
                        {
                            GetNode<CanvasLayer>("Title").Visible = false;
                            gameState = GameState.gsInitialize;
                        });
                    }

                    break;
                }

            case GameState.gsInitialize:
                {
                    GetNode<Node2D>("Game").Visible = true;
                    GetNode<CanvasLayer>("HUD").Visible = true;

                    StopAudio("MainTheme");

                    InitializeLevel();
                    UpdateHUD(delta);

                    PlayAudio("ExplosionAudio");

                    Fade(0, 1.0, () => gameState = GameState.gsPlay);

                    break;
                }

            case GameState.gsPlay:
                {
                    if (!FreezeMode)
                    {
                        RockfordStatusBag.Update(delta);
                        ProcessLevel(delta);
                    }
                    UpdateHUD(delta);

                    // check if time is gone...
                    if (RockfordStatusBag.TimeLeft <= 0)
                        gameState = GameState.gsTimeout;

                    break;
                }

            case GameState.gsTimeout:
                {
                    gameOverTimer ??= new Timer(0.5);

                    if (gameOverTimer.IsElapsed(delta))
                        gameState = GameState.gsGameOverPressFire;

                    UpdateHUD(delta);
                    break;
                }

            case GameState.gsChangeRoom:
                {
                    Fade(1, 0.5, () =>
                    {
                        dungeonRoom.Deactivate();

                        roomConnection = changeRoomContext.dungeonRoomConnection;
                        rommConnectionSide = changeRoomContext.connectionSide;

                        dungeonRoom = changeRoomContext.dungeonRoomConnection.DestinationRoom;

                        dungeonRoom.Activate(this, rommConnectionSide);

                        Fade(0, 0.5, () => gameState = GameState.gsPlay);
                    });

                    break;
                }

            case GameState.gsRockfordDead:
                {
                    gameState = GameState.gsGameOver;
                    break;
                }

            case GameState.gsGameOver:
                {
                    gameOverTimer ??= new Timer(0.5);

                    if (gameOverTimer.IsElapsed(delta))
                        gameState = GameState.gsGameOverPressFire;

                    ProcessLevel(delta);
                    UpdateHUD(delta);

                    break;
                }

            case GameState.gsLevelDone:
                {
                    gameOverTimer ??= new Timer(0.5);

                    if (gameOverTimer.IsElapsed(delta))
                    {
                        Hud hud = GetNode<CanvasLayer>("HUD") as Hud;
                        hud.ShowLevelCompleted(this);

                        gameState = GameState.gsLevelBonus;
                    }

                    ProcessLevel(delta);
                    UpdateHUD(delta);

                    break;
                }

            case GameState.gsLevelBonus:
                {
                    UpdateHUD(delta);

                    break;
                }

            case GameState.gsLevelDonePressFire:
                {
                    UserEvent userEvent = GetInputEvent(delta);
                    if (userEvent == UserEvent.ueFire)
                    {
                        Fade(1, 0.5, () =>
                        {
                            Hud hud = GetNode<CanvasLayer>("HUD") as Hud;
                            hud.HideLevelCompleted();

                            NextLevel();
                            Fade(0, 0.8, () => gameState = GameState.gsPlay);
                        });
                    }
                    break;
                }

            case GameState.gsGameOverPressFire:
                {
                    UserEvent userEvent = GetInputEvent(delta);
                    if (userEvent == UserEvent.ueFire)
                    {
                        Fade(1, 0.5, () =>
                        {
                            ShutdownLevel();
                            gameOverTimer = null;

                            gameState = GameState.gsBoot;
                        });
                    }

                    break;
                }
        }

    }

    private void HandleInput(double delta)
    {
        if (!inputEnabled)
        {
            disableInputDelayTime += delta;
            if (disableInputDelayTime < disableInputDelay)
                return;

            disableInputDelayTime = 0;
            inputEnabled = true;
        }

        if (Input.IsActionPressed("ui_left"))
        {
            eventQueue.Enqueue(UserEvent.ueLeft);
            inputEnabled = false;
        }
        else if (Input.IsActionPressed("ui_right"))
        {
            eventQueue.Enqueue(UserEvent.ueRight);
            inputEnabled = false;
        }
        else if (Input.IsActionPressed("ui_up"))
        {
            eventQueue.Enqueue(UserEvent.ueUp);
            inputEnabled = false;
        }
        else if (Input.IsActionPressed("ui_down"))
        {
            eventQueue.Enqueue(UserEvent.ueDown);
            inputEnabled = false;
        }
        else if (Input.IsActionPressed("ui_accept"))
            eventQueue.Enqueue(UserEvent.ueFire);
    }

    private void HandleMultipleInput(double delta)
    {
        currentUserEvent = UserEvent.ueNone;

        if (Input.IsActionPressed("ui_accept"))
            currentUserEvent |= UserEvent.ueFire;

        if (Input.IsActionPressed("ui_left"))
        {
            currentUserEvent |= UserEvent.ueLeft;
        }
        else if (Input.IsActionPressed("ui_right"))
        {
            currentUserEvent |= UserEvent.ueRight;
        }
        else if (Input.IsActionPressed("ui_up"))
        {
            currentUserEvent |= UserEvent.ueUp;
        }
        else if (Input.IsActionPressed("ui_down"))
        {
            currentUserEvent |= UserEvent.ueDown;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        HandleMultipleInput(delta);
        GameLoopManagement(delta);
    }

    #region Room functions
    public BaseGridObjectController GetGridItem(int x, int y)
    {
        return (currentGameMode == GameMode.gmClassic) ? classicLevel.GetGridItem(x, y) : dungeonRoom.GetGridItem(x, y);
    }

    public void ReplaceGridItem(int x, int y, ItemType newItemType)
    {
        if (currentGameMode == GameMode.gmClassic)
            classicLevel.ReplaceGridItem(x, y, newItemType);
        else
            dungeonRoom.ReplaceGridItem(x, y, newItemType);
    }
    public void SwapGridItems(Vector2I prevPosition, Vector2I newPosition, bool replaceNext)
    {
        if (currentGameMode == GameMode.gmClassic)
            classicLevel.SwapGridItems(prevPosition, newPosition, replaceNext);
        else
            dungeonRoom.SwapGridItems(prevPosition, newPosition, replaceNext);
    }

    public void RemoveGridItem(Vector2I position)
    {
        if (currentGameMode == GameMode.gmClassic)
            classicLevel.RemoveGridItem(position);
        else
            dungeonRoom.RemoveGridItem(position);
    }

    public Vector2I GetRockfordPosition()
    {
        return (currentGameMode == GameMode.gmClassic) ? classicLevel.GetRockfordPosition() : dungeonRoom.GetRockfordPosition();
    }

    public void OpenTreasureChest(BaseGridObjectController gridItem)
    {
        (gridItem as TreasureChestController).Open();
    }

    public void ChangeRoom(DungeonRoomConnection dungeonRoomConnection, DungeonRoom.Connection connectionSide)
    {
        changeRoomContext = new() { dungeonRoomConnection = dungeonRoomConnection, connectionSide = connectionSide };
        gameState = GameState.gsChangeRoom;
    }

    public void NextLevel()
    {
        if (currentGameMode == GameMode.gmClassic)
            classicLevel.NextLevel();
        else
        {
            // TODO rebuild new dungeon
        }
    }
    #endregion
}
