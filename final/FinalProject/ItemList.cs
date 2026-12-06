public abstract class ItemList
{
    protected List<Item> _itemList= new List<Item>();
    public ItemList()
    {
        
    }
    public void AddItem(Item item)
    {
        _itemList.Add(item);
    }
    public abstract List<Item> GetItemList();
    public abstract string GetSaveString();
}