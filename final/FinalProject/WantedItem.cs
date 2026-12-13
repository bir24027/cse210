public class WantedItem : Item
{
    private bool _priority;
    public WantedItem(string name, float cost, bool priority):base(name,cost,"Want")
    {
        _priority = priority;
    }
    public WantedItem(string saveString):base(saveString)
    {
        List<string> saveData = saveString.Split("|").ToList();
        _priority = bool.Parse(saveData[4]);
    }

    public override string GetSaveString()
    {
        return $"{base.GetSaveString()}|{_priority}";
    }
    public bool GetPriority()
    {
        return _priority;
    }
    public HaveItem ToHaveItem()
    {
        return new HaveItem(GetName(),GetCost());
    }
        public override ListViewItem GetDisplayVersion()
    {
        string priority;
        if (GetPriority())
        {
            priority = "High";
        }
        else
        {
            priority = "Low";
        }
        return new ListViewItem(new [] {GetName(),$"${GetCost().ToString("N")}",priority});
    }
}