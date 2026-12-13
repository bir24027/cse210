using System.ComponentModel;
using System.Security.Permissions;

public class Budget
{
    private List<BudgetCategory> _budgetCategories= new List<BudgetCategory>();
    public Budget()
    {
        _budgetCategories.Add(new BudgetCategory("Payment",100000));
        _budgetCategories.Add(new BudgetCategory("Uncategorized",50000));

    }
    public Budget(string saveString)
    {
        string [] saveData= saveString.Split("^");
        foreach (string category in saveData)
        {
           if (category == "Budget")
            {
                
            } 
            else
            {
                _budgetCategories.Add(new BudgetCategory(category));
            }
        }
    }
    public List <BudgetCategory> GetBudgetCategories()
    {
        return _budgetCategories;
    }
    public float GetRemainingExpenses()
    {
        float remainingBalance = 0;
        foreach (BudgetCategory category in GetBudgetCategories())
        {
            if (category.GetName() != "Payment"&&category.GetName()!="Uncategorized")
            {
                remainingBalance+=category.GetRemainingExpense();
            }
        }
        return remainingBalance;
    }
    public void PayForBudgetItem(BudgetCategory budgetCategory, float amount)
    {
        budgetCategory.PayAmount(amount);
    }
    public string GetSaveString()
    {
        string saveString = "Budget";
        foreach (BudgetCategory category in _budgetCategories)
        {
            saveString += $"^{category.GetSaveString()}";
        }
        return saveString;
    }
    public void AddCategory(BudgetCategory budgetCategory)
    {
        _budgetCategories.Add(budgetCategory);
    }
    public BudgetCategory GetBudgetCategory(string categoryName)
    {
        foreach (BudgetCategory budgetCategory in _budgetCategories)
        {
            if (budgetCategory.GetName() == categoryName)
            {
                return budgetCategory;
            }
        }
        throw new Exception("Budget Category not Found.");
    }
    
}