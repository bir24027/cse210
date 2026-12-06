public class Budget
{
    private List<BudgetCategory> _budgetCategories= new List<BudgetCategory>();
    public Budget()
    {
        
    }
    public List <BudgetCategory> GetBudgetCategories()
    {
        return _budgetCategories;
    }
    public float GetRemainingExpenses()
    {
        throw new NotImplementedException();
    }
    public void PayForBudgetItem(BudgetCategory budgetCategory, float amount)
    {
        throw new NotImplementedException();
    }
    public string GetSaveString()
    {
        throw new NotImplementedException();
    }
    public void AddCategory(BudgetCategory budgetCategory)
    {
        _budgetCategories.Add(budgetCategory);
    }
    public BudgetCategory GetBudgetCategory(string categoryName)
    {
        foreach (BudgetCategory budgetCategory in _budgetCategories)
        {
            if (budgetCategory.GetName()==categoryName)
            {
                return budgetCategory;
            }
        }
        throw new Exception("Budget Category not Found.");
    }
}