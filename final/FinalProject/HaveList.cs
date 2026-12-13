public class HaveList:ItemList
{
    public HaveList():base("Have")
    {
        
    }
    public HaveList(string[] saveData):base(saveData)
    {
        
    }

    public ListViewItem GetDisplayVersion(HaveItem item)
    {

        return item.GetDisplayVersion();
    }
    public Item GetMostRecentlyObtainedItem()
    {
        throw new NotImplementedException();
    }

}