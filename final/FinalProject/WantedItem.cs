public class WantedItem : Item
{
    private bool _priority;
    public WantedItem(string name, float cost, bool priority):base(name,cost)
    {
        _priority=priority;
    }

    public override string GetSaveString()
    {
        throw new NotImplementedException();
    }
    public bool GetPriority()
    {
        return _priority;
    }
    public HaveItem ToHaveItem()
    {
        throw new NotImplementedException();
    }
}