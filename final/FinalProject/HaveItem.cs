public class HaveItem:Item
{
    private DateTime _acquiredDate; 
    public HaveItem(string name, float cost):base(name, cost,"Have")
    {
        _acquiredDate = DateTime.Now;
    }
    public HaveItem(string saveString):base(saveString)
    {
        _acquiredDate = DateTime.Parse(saveString.Split("|")[4]);
    }
    public override string GetSaveString()
    {
        return $"{base.GetSaveString()}|{_acquiredDate.ToString()}";
    }
    public override ListViewItem  GetDisplayVersion()
    {

        return new ListViewItem(new [] {GetName(),$"${GetCost().ToString("N")}",_acquiredDate.ToString()});
    }
}