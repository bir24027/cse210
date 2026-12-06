public class HaveList:ItemList
{
    public HaveList()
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
        public ListViewItem GetDisplayVersion(HaveItem item)
    {

        return new ListViewItem(new [] {item.GetName(),$"${item.GetCost().ToString("N")}"});
    }

}