

public class WantedList:ItemList
{
    public WantedList():base("Want")
    {
        
    }
    public WantedList(string [] saveData):base(saveData)
    {
        
    }


    public List<Item> GetAffordableItems(float currentBalance)
    {
        List<Item> itemsAffordable = new List<Item>();
        foreach(Item item in _itemList)
        {
            if (item.GetCost()<currentBalance)
            {
                itemsAffordable.Add(item);
            }
        }
        return itemsAffordable;
    }
    public ListViewItem GetDisplayVersion(WantedItem item)
    {
        return item.GetDisplayVersion();
    }
    public WantedItem FindItem(string name)
    {
        foreach (WantedItem item in _itemList)
        {
            if (item.GetName() == name)
            {
                return item;
            }
        }
        string availableItems = "";
        foreach (WantedItem item in _itemList)
        {
            availableItems += $"{item.GetName()},";
        }
        throw new Exception($"Item not found: '{name}'. Avaliable items: {availableItems}");
    }
    public void Remove(WantedItem item)
    {
        _itemList.Remove(item);
    }

}
