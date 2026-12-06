public class BudgetCategory
{
    private string _name;
    private float _monthlyAmount;
    private float _currentAmountPaid=0;
    public BudgetCategory(string name, float amount)
    {
        _name=name;
        _monthlyAmount=amount;
    }
    public string GetName()
    {
        return _name;
    }
    public float GetRemainingExpense()
    {
        throw new NotImplementedException();
    }
    public string GetSaveString()
    {
        throw new NotImplementedException();
    }
    public void PayAmount(float payAmount)
    {
        _currentAmountPaid+=payAmount;
    }
}