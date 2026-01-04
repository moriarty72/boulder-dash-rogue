public partial class TreasureChestController : BaseGridObjectController
{
    private enum Status
    {
        Opened,
        Closed
    }

    private Status currentState = Status.Closed;

    public void Open()
    {
        currentState = Status.Opened;
        (NodeObject as TreasureChest).Open();
    }

    public override void Respawn()
    {
        base.Respawn();
        if (currentState == Status.Opened)
            (NodeObject as TreasureChest).Open();
    }

}