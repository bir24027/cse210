public class Transaction
{
    private string _name;
    private float _amount;
    private string _memo;
    private bool _type;
    private BudgetCategory _budgetCategory;
    public Transaction(string name, float amount, string memo, bool type, BudgetCategory budgetCategory)
    {
       if (memo=="")
        {
            memo="No memo";
        }
       _name=name;
       _type=type;
       _memo=memo;
       _amount=amount;
       _budgetCategory=budgetCategory; 
    }
    public Transaction(string saveString, Budget budget)
    {
        try
        {

        string [] saveData= saveString.Split("|");
        _name=saveData[1];
        _amount=float.Parse(saveData[2]);
        _type=bool.Parse(saveData[3]);
        _memo=saveData[4];
        _budgetCategory=budget.GetBudgetCategory(saveData[5]);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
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
        string displayAmount;
        if (_amount<0)
        {
            displayAmount = $"-${_amount/-1}";
        }
        else
        {
            displayAmount = $"${_amount}";
        }
        string categoryName = _budgetCategory.GetName();
        if (categoryName == "Payment")
        {
            categoryName = "Income";
        }

        return new ListViewItem(new [] {_name, _memo, displayAmount,categoryName});
    }
    public string GetSaveString()
    {
        return $"Transaction|{_name}|{_amount}|{_type}|{_memo}|{_budgetCategory.GetName()}";
    }
    public float GetAmount()
    {
        return _amount;
    }
}