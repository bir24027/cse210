public class HaveItem:Item
{
    public HaveItem(string name, float cost):base(name, cost)
    {
        
    }
    public override string GetSaveString()
    {
        throw new NotImplementedException();
    }
}