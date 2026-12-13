public class BudgetCategory
{
    private string _name;
    private float _monthlyAmount;
    private float _currentAmountPaid=0;
    private DateTime _lastReset;
    public BudgetCategory(string name, float amount)
    {
        _name = name;
        _monthlyAmount = amount;
        _lastReset=DateTime.Now;
    }
    public BudgetCategory(string saveString)
    {
        List<string> saveData = saveString.Split("|").ToList();
        _name = saveData[1];
        _monthlyAmount = float.Parse(saveData[2]);
        _currentAmountPaid = float.Parse(saveData[3]);
        _lastReset = DateTime.Parse(saveData[4]);
        DateTime today = DateTime.Now;
        if (today.Month != _lastReset.Month)
        {
            _lastReset = today;
            _currentAmountPaid = 0;
        }
    }
    public string GetName()
    {
        return _name;
    }
    public float GetRemainingExpense()
    {
        return _monthlyAmount-_currentAmountPaid;
    }
    public string GetSaveString()
    {
        return $"Budget Category|{_name}|{_monthlyAmount}|{_currentAmountPaid}|{_lastReset.ToString()}";
    }
    public void PayAmount(float payAmount)
    {
        _currentAmountPaid += payAmount;
    }
    public ListViewItem GetDisplayVersion()
    {
        return new ListViewItem(new string [] {_name, $"${_monthlyAmount.ToString()}",$"${_currentAmountPaid.ToString()}",$"${GetRemainingExpense().ToString()}",_lastReset.ToString()});
    }
}