public abstract class Item
{
    private string _name;
    private float _cost;
    public Item(string name, float cost)
    {
        _name=name;
        _cost=cost;
    }
    public float GetCost()
    {
        return _cost;
    }
    public string GetName()
    {
        return _name;
    }
    public abstract string GetSaveString();
}