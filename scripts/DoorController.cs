using Godot;
using ProceduralDungeon.Level;
using System;
using System.Data;
using System.Dynamic;

public partial class DoorController : BaseGridObjectController
{
    public enum State
    {
        Locked,
        Opened
    }

    public enum Color : int
    {
        None,
        Blue,
        Green,
        Red,
        Silver,
        Yellow,
        Brown
    }

    public State CurrentState = State.Locked;
    public Color CurrentColor = Color.Brown;

    public DungeonRoomConnection RoomConnection = null;
    public DungeonRoom.Connection ConnectionSide;

    public void Initialize()
    {
        SetupNodeObject();
    }

    public void Unlock()
    {
        CurrentState = State.Opened;
    }

    public override void ProcessAndUpdate(double delta)
    {
        SetupNodeObject();
    }

    private void SetupNodeObject()
    {
        if (NodeObject == null)
            return;

        if (CurrentState == State.Opened)
        {
            (NodeObject as Door).SetColorAndState(CurrentColor.ToString(), 1);
        }
        else
        {
            (NodeObject as Door).SetColorAndState(CurrentColor.ToString(), 0);
        }        
    }
}