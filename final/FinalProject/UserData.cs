public class UserData
{
    private List <Transaction> _transactionList= new List<Transaction>();
    private float _balance=0;
    private WantedList _wantList= new WantedList();
    private HaveList _haveList= new HaveList();
    private Budget _budget= new Budget();
    public UserData()
    {
        
    }
    public float GetCurrentBalance()
    {
        return _balance;
    }
    public float GetSpendableBalance()
    {
        throw new NotImplementedException();
    }
    public Budget GetBudget()
    {
        return _budget;
    }
    public WantedList GetWantList()
    {
        return _wantList;
    }
    public HaveList GetHaveList()
    {
        return _haveList;
    }
    public List<Transaction> GetTransactionList()
    {
        return _transactionList;
    }
    public string GetSaveString()
    {
        throw new NotImplementedException();
    }

    public ListViewItem AddWantItem(WantedItem item)
    {
        _wantList.AddItem(item);
        return _wantList.GetDisplayVersion(item);
    }
    public ListViewItem AddHaveItem(HaveItem item)
    {
        _haveList.AddItem(item);
        return _haveList.GetDisplayVersion(item);
    }
    public BudgetCategory GetBudgetCategory(string categoryName)
    {
        return _budget.GetBudgetCategory(categoryName);
    }
    public ListViewItem AddTransaction(Transaction transaction)
    {
        _transactionList.Add(transaction);
        if (transaction.GetTransactionType())
        {
            _balance+=transaction.GetAmount();
        }
        else
        {
           _balance-=transaction.GetAmount(); 
        }
        return transaction.GetDisplayVersion();
    }
    public void AddBudgetCategory(BudgetCategory budgetCategory)
    {
        _budget.AddCategory(budgetCategory);
    }
}