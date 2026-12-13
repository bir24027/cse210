public class UserData
{
    private List <Transaction> _transactionList = new List<Transaction>();
    private float _balance = 0;
    private WantedList _wantList =  new WantedList();
    private HaveList _haveList = new HaveList();
    private Budget _budget = new Budget();
    public UserData()
    {
        
    }
    public UserData(string[] saveData)
    {
        foreach (string line in saveData)
        {
            string[] data = line.Split("^");
            if(data[0].Split("|")[0] == "ItemList")
            {
                string [] itemListData = data[0].Split("|");
                if (itemListData[1] == "Want")
                {

                    _wantList=new WantedList(data); 
                }
                else if(itemListData[1] == "Have")
                {
                    _haveList = new HaveList(data);
                }
            }
            else if(data[0] == "Transactions")
            {
                List<string>savedTransactions = new List<string>();
                foreach (string transactionData in data)
                {
                    if(transactionData == "Transactions")
                    {
                        
                    }
                    else
                    {
                        _transactionList.Add(new Transaction(transactionData,_budget));
                    }
                }

            }
            else if(data[0] == "Budget")
            {
                _budget= new Budget(line);
            }
            else if(data[0] == "Balance")
            {
                _balance = float.Parse(data[1]);
            }
        }
    }
    public string GetSaveString()
    {
        string saveString = $"";
        string transactionsString = "Transactions";
        foreach (Transaction transaction in _transactionList)
        {
            transactionsString += $"^{transaction.GetSaveString()}";
        }
            saveString += $"{_wantList.GetSaveString()}\n";
            saveString += $"{_haveList.GetSaveString()}\n";
            saveString += $"{_budget.GetSaveString()}\n";
            saveString += $"{transactionsString}\n";
            saveString += $"Balance^{_balance}";

        return saveString;
    }
    public float GetCurrentBalance()
    {
        return _balance;
    }
    public float GetSpendableBalance()
    {
        float spendableBalance = _balance-_budget.GetRemainingExpenses();

        return spendableBalance;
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
            _balance += transaction.GetAmount();
        }
        else
        {
           _balance -= transaction.GetAmount(); 
        }
        if (_budget.GetBudgetCategories().Contains(transaction.GetBudgetCategory()))
        {
            _budget.PayForBudgetItem(transaction.GetBudgetCategory(),transaction.GetAmount());
        }
        return transaction.GetDisplayVersion();
    }
    public void AddBudgetCategory(BudgetCategory budgetCategory)
    {
        _budget.AddCategory(budgetCategory);
    }
    public List<Item> GetAffordableWantedItems()
    {
        return _wantList.GetAffordableItems(GetSpendableBalance());
    }
    public WantedItem FindWantItemByName(string name)
    {
       return  _wantList.FindItem(name);
    }
    public void RemoveWantItem(WantedItem item)
    {
        _wantList.Remove(item);
    }
}