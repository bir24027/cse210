public abstract class ItemList
{
    protected List<Item> _itemList = new List<Item>();
    private string _type;
    public ItemList(string type)
    {
        _type=type;
    }
    public ItemList(string[] saveData)
    {
        foreach (string item in saveData)
        {
            if (! item.Contains("ItemList"))
            {
            string [] itemData = item.Split("|");
            if (itemData[1] == "Want")
            {
                _itemList.Add(new WantedItem(item));
            }
            else if (itemData[1] == "Have")
            {
                _itemList.Add(new HaveItem(item));
            }
            }
        }
    }
    public void AddItem(Item item)
    {
        _itemList.Add(item);
    }
    public  List<Item> GetItemList()
    {
        return _itemList;
    }
    public virtual string GetSaveString()
    {
        string saveString = $"ItemList|{_type}";
        foreach (Item item in _itemList)
        {
            saveString += $"^{item.GetSaveString()}";
        }

        return saveString;
    }
}