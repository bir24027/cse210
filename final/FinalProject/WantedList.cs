public class WantedList:ItemList
{
    public WantedList()
    {
        
    }
    public override List<Item> GetItemList()
    {
        throw new NotImplementedException();
    }
    public override string GetSaveString()
    {
        throw new NotImplementedException();
    }
    public List<Item> GetAffordableItems()
    {
        throw new NotImplementedException();
    }
    public ListViewItem GetDisplayVersion(WantedItem item)
    {
        string priority;
        if (item.GetPriority())
        {
            priority="High";
        }
        else
        {
            priority="Low";
        }
        return new ListViewItem(new [] {item.GetName(),$"${item.GetCost().ToString("N")}",priority});
    }

}
