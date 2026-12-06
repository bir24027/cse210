public class Transaction
{
    private string _name;
    private float _amount;
    private string _memo;
    private bool _type;
    private BudgetCategory _budgetCategory;
    public Transaction(string name, float amount, string memo, bool type, BudgetCategory budgetCategory)
    {
       _name=name;
       _type=type;
       _memo=memo;
       _amount=amount;
       _budgetCategory=budgetCategory; 
    }
    public bool GetTransactionType()
    {
        return _type;
    }
    public string GetName()
    {
        return _name;
    }
    public string getMemo()
    {
        return _memo;
    }
    public BudgetCategory GetBudgetCategory()
    {
        return _budgetCategory;
    }
    public ListViewItem GetDisplayVersion()
    {
        return new ListViewItem(new [] {_name, _memo, _amount.ToString(),_budgetCategory.GetName()});
    }
    public string GetSaveString()
    {
        throw new NotImplementedException();
    }
    public float GetAmount()
    {
        return _amount;
    }
}