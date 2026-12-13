public abstract class Item
{
    private string _name;
    private float _cost;
    private string _type;
    public Item(string name, float cost, string type)
    {
        _name=name;
        _cost=cost;
        _type=type;
    }
    public Item(string saveString)
    {
        List<string> saveData= saveString.Split("|").ToList();
        _name = saveData[2];
        _cost = float.Parse(saveData[3]);
        _type = saveData[1];
    }
    public float GetCost()
    {
        return _cost;
    }
    public string GetName()
    {
        return _name;
    }
    public virtual string GetSaveString()
    {
        return $"Item|{_type}|{_name}|{_cost}";
    }
    public abstract ListViewItem GetDisplayVersion();
}