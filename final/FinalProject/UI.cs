using System.CodeDom;
using System.Net;
using System.Transactions;
using System.Xml;

public class UI:Form
{
    private Label _titleLabel = new Label();
    private Label _currentBalanceLabel = new Label();
    private Label _statusLabel = new Label();
    private UserData _userData = new UserData();
    private ListView _transactionDisplay = new ListView();
    private ListView _budgetCategoryDisplay = new ListView();
    private ListView _wantListDisplay = new ListView();
    private ListView _haveListDisplay = new ListView();
    private ComboBox _objectTypeSelector = new ComboBox();
    private ComboBox _itemTypeSelector = new ComboBox();
    private ComboBox _typeSelector = new ComboBox();
    private string _transactionType = "Withdrawl";
    private CheckBox _affordableItems = new CheckBox();
    private ComboBox _budgetCategorySelector = new ComboBox();
    private ComboBox _prioritySelector = new ComboBox();
    private TextBox _nameEntry = new TextBox();
    private TextBox _memoEntry = new TextBox();
    private Label _costLabel = new Label();
    private NumericUpDown _costEntry = new NumericUpDown();
    private Button _submitButton = new Button();
    private FileManager _fileManager = new FileManager();
    private Button _saveButton = new Button();
    private Button _loadButton = new Button();
    private TableLayoutPanel _windowLayout = new TableLayoutPanel();
    private Button _toHaveItem = new Button();
    private Exception _criticalException = new Exception("The app encountered an unrecoverable error.");
    private Label _affordableLabel = new Label();
    public UI()
    {

        Text = "Asset Manager";
        Size=new Size(1000,600);
        StartPosition = FormStartPosition.CenterScreen;
        _windowLayout.Dock = DockStyle.Fill;
        _windowLayout.AutoSize = false;
        _windowLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _windowLayout.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
        _windowLayout.AutoSize=true;
        _windowLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _titleLabel.Dock = DockStyle.Fill;
        _titleLabel.AutoSize = true;
        _titleLabel.Text = "Asset Manager";
        _titleLabel.TextAlign = ContentAlignment.TopCenter;
        _titleLabel.Font = new Font(_titleLabel.Font.FontFamily,15f);
        _currentBalanceLabel.Dock = DockStyle.Fill;
        _currentBalanceLabel.AutoSize = true;
        _currentBalanceLabel.Text = "$0.00";
        _currentBalanceLabel.TextAlign = ContentAlignment.TopCenter;
        _currentBalanceLabel.Font = new Font(_titleLabel.Font.FontFamily,13f);
        _objectTypeSelector.Dock = DockStyle.Fill;
        _objectTypeSelector.AllowDrop = true;
        _objectTypeSelector.Items.Add("Choose a type");
        _objectTypeSelector.SelectedIndex = 0;
        _objectTypeSelector.Items.Add("Item");
        _objectTypeSelector.Items.Add("Transaction");
        _objectTypeSelector.Items.Add("Budget Category");
        _objectTypeSelector.DropDownStyle = ComboBoxStyle.DropDownList;
        _objectTypeSelector.SelectedIndexChanged += TypeChange;
        _itemTypeSelector.Items.Add("Choose a type");
        _itemTypeSelector.Items.Add("Want");
        _itemTypeSelector.Dock = DockStyle.Fill;
        _itemTypeSelector.Items.Add("Have");
        _itemTypeSelector.SelectedIndex = 0;;
        _itemTypeSelector.SelectedIndexChanged += ItemTypeChange;
        _nameEntry.Dock = DockStyle.Fill;
        _nameEntry.AcceptsReturn = false;
        _nameEntry.AcceptsTab = false;
        _nameEntry.PlaceholderText = "Name";
        _nameEntry.TextChanged += Update;
        _memoEntry.PlaceholderText = "Memo";
        _memoEntry.TextChanged += Update;
        _memoEntry.AcceptsReturn = false;
        _memoEntry.Dock = DockStyle.Fill;
        _submitButton.Dock = DockStyle.Fill;
        _submitButton.AutoSize = true;
        _submitButton.Text = "Submit";
        _submitButton.Click += ButtonPress;
        _saveButton.Click += ButtonPress;
        _saveButton.Dock = DockStyle.Fill;
        _saveButton.AutoSize = true;
        _saveButton.Text = "Save";
        _loadButton.Dock = DockStyle.Fill;
        _loadButton.Click += ButtonPress;
        _loadButton.Text = "Load";
        _loadButton.AutoSize = true;
        _budgetCategorySelector.Dock = DockStyle.Fill;
        _budgetCategorySelector.SelectedIndexChanged += SetPaymentType;
        _budgetCategorySelector.DropDownStyle = ComboBoxStyle.DropDownList;
        _budgetCategorySelector.Items.Add("Select a budget category");
        _budgetCategorySelector.Items.Add("Income");
        _budgetCategorySelector.Items.Add("Uncategorized");
        _budgetCategorySelector.SelectedIndex = 0;
        _budgetCategorySelector.SelectedIndexChanged += Update;
        _prioritySelector.DropDownStyle = ComboBoxStyle.DropDownList;
        _prioritySelector.Dock = DockStyle.Fill;
        _prioritySelector.Items.Add("Select Priority");
        _prioritySelector.Items.Add("High Priority");
        _prioritySelector.Items.Add("Low Priority");
        _prioritySelector.SelectedIndex = 0;
        _prioritySelector.SelectedIndexChanged += Update;
        _statusLabel.Dock = DockStyle.Fill;
        _statusLabel.TextAlign = ContentAlignment.BottomCenter;
        _costLabel.Text = "Amount in $";
        _costLabel.Dock = DockStyle.Fill;
        _costEntry.Dock = DockStyle.Fill;
        _costEntry.ValueChanged += Update;
        _costEntry.DecimalPlaces = 2;
        _costEntry.Maximum = 1000000;
        _costEntry.ThousandsSeparator = true;
        _itemTypeSelector.DropDownStyle = ComboBoxStyle.DropDownList;
        _typeSelector.DropDownStyle = ComboBoxStyle.DropDownList;
        _typeSelector.Items.Add("Transactions");
        _typeSelector.Items.Add("Want List");
        _typeSelector.Items.Add("Have List");
        _typeSelector.Items.Add("Budget Categories");
        _typeSelector.SelectedIndex = 0;
        _typeSelector.SelectedIndexChanged += ListTypeChange;
        _typeSelector.Dock = DockStyle.Fill;
        _transactionDisplay.Dock = DockStyle.Fill;
        _haveListDisplay.Dock = DockStyle.Fill;
        _haveListDisplay.View = View.Details;
        _haveListDisplay.Columns.Add("Name",_haveListDisplay.ClientSize.Width/3);
        _haveListDisplay.Columns.Add("Price",_haveListDisplay.ClientSize.Width/3);
        _haveListDisplay.Columns.Add("Aquistion Date",_haveListDisplay.ClientSize.Width/3);
        _wantListDisplay.Columns.Add("Name",_wantListDisplay.ClientSize.Width/3);
        _wantListDisplay.Columns.Add("Price",_wantListDisplay.ClientSize.Width/3);
        _wantListDisplay.Columns.Add("Priority",_wantListDisplay.ClientSize.Width/3);
        _wantListDisplay.View = View.Details;
        _haveListDisplay.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        _wantListDisplay.Dock = DockStyle.Fill;
        _wantListDisplay.FullRowSelect = true;
        _haveListDisplay.FullRowSelect = true;
        _transactionDisplay.View = View.Details;
        _transactionDisplay.Columns.Add("Name",_transactionDisplay.ClientSize.Width/4);
        _transactionDisplay.Columns.Add("Memo",_transactionDisplay.ClientSize.Width/4);
        _transactionDisplay.Columns.Add("Amount",_transactionDisplay.ClientSize.Width/4);
        _costLabel.Visible = false;
        _transactionDisplay.Columns.Add("Budget Category",_transactionDisplay.ClientSize.Width/4);
        _transactionDisplay.FullRowSelect = true;
        _budgetCategoryDisplay.Dock = DockStyle.Fill;
        _budgetCategoryDisplay.View = View.Details;
        _budgetCategoryDisplay.Columns.Add("Name",_budgetCategoryDisplay.ClientSize.Width/5);
        _budgetCategoryDisplay.Columns.Add("Total Monthly Amount",_budgetCategoryDisplay.ClientSize.Width/5);
        _budgetCategoryDisplay.Columns.Add("Current Amount Paid",_budgetCategoryDisplay.ClientSize.Width/5);
        _budgetCategoryDisplay.Columns.Add("Remaining for the Month",_budgetCategoryDisplay.ClientSize.Width/5);
        _budgetCategoryDisplay.Columns.Add("Last Reset Date",_budgetCategoryDisplay.ClientSize.Width/5);
        _budgetCategoryDisplay.Visible = false;
        _itemTypeSelector.Visible = false;
        _nameEntry.Visible = false;
        _memoEntry.Visible = false;
        _budgetCategorySelector.Visible = false;
        _prioritySelector.Visible = false;
        _costEntry.Visible = false;
        _submitButton.Visible = false;
        _wantListDisplay.Visible = false;
        _haveListDisplay.Visible = false;
        _toHaveItem.Visible = false;
        _toHaveItem.Text = "Move to Have List";
        _toHaveItem.Dock = DockStyle.Fill;
        _toHaveItem.AutoSize = true;
        _toHaveItem.Enabled = false;
        _toHaveItem.Click += ButtonPress;
        _affordableItems.Click += ButtonPress;
        
        _affordableLabel.Text = "Affordable";
        _affordableLabel.Dock=DockStyle.Fill;
        _affordableItems.Visible = false;
        _affordableLabel.Visible = false;
        _wantListDisplay.SelectedIndexChanged += WantItemSelected;
        _windowLayout.Controls.Add(_titleLabel,0,0);
        _windowLayout.Controls.Add(_currentBalanceLabel,0,1);
        _windowLayout.Controls.Add(_objectTypeSelector,0,2);
        _windowLayout.Controls.Add(_itemTypeSelector,0,4);
        _windowLayout.Controls.Add(_nameEntry,0,3);
        _windowLayout.Controls.Add(_memoEntry,0,4);
        _windowLayout.Controls.Add(_budgetCategorySelector,0,5);
        _windowLayout.Controls.Add(_prioritySelector,0,5);
        _windowLayout.Controls.Add(_costLabel,0,7);
        _windowLayout.Controls.Add(_costEntry,0,8);
        _windowLayout.Controls.Add(_submitButton,0,9);
        _windowLayout.Controls.Add(_saveButton,0,10);
        _windowLayout.Controls.Add(_loadButton,0,11);
        _windowLayout.Controls.Add(_typeSelector,0,12);
        _windowLayout.Controls.Add(_transactionDisplay,0,13);
        _windowLayout.Controls.Add(_wantListDisplay,0,13);
        _windowLayout.Controls.Add(_haveListDisplay,0,13);
        _windowLayout.Controls.Add(_budgetCategoryDisplay,0,13);
        _windowLayout.Controls.Add(_affordableLabel,0,14);
        _windowLayout.Controls.Add(_affordableItems,0,15);
        _windowLayout.Controls.Add(_toHaveItem,0,16);
        _windowLayout.Controls.Add(_statusLabel,0,17);
        Controls.Add(_windowLayout);
        AllowTransparency = true;
        Resize += WindowResize;
        FeatureManager();
        WindowResize(new object(), new EventArgs());
        EnforceRules();

    }
    private void FeatureManager()
    {

    }
    private void SetPaymentType(object sender, EventArgs e)
    {
        if (_budgetCategorySelector.Text == "Payment")
        {
            _transactionType = "Deposit";
        }
        else
        {
            _transactionType = "Withdrawl";
        }
    }
    private void WindowResize(object sender, EventArgs args)
    {
        _wantListDisplay.Columns[0].Width = _wantListDisplay.ClientSize.Width/3;
        _wantListDisplay.Columns[1].Width = _wantListDisplay.ClientSize.Width/3;
        _wantListDisplay.Columns[2].Width = _wantListDisplay.ClientSize.Width/3;
        _haveListDisplay.Columns[0].Width = _haveListDisplay.ClientSize.Width/3;
        _haveListDisplay.Columns[1].Width = _haveListDisplay.ClientSize.Width/3;
        _haveListDisplay.Columns[2].Width = _haveListDisplay.ClientSize.Width/3;
        _transactionDisplay.Columns[0].Width = _transactionDisplay.ClientSize.Width/4;
        _transactionDisplay.Columns[1].Width = _transactionDisplay.ClientSize.Width/4;
        _transactionDisplay.Columns[2].Width = _transactionDisplay.ClientSize.Width/4;
        _transactionDisplay.Columns[3].Width = _transactionDisplay.ClientSize.Width/4;
        _budgetCategoryDisplay.Columns[0].Width = _budgetCategoryDisplay.ClientSize.Width/5;
        _budgetCategoryDisplay.Columns[1].Width = _budgetCategoryDisplay.ClientSize.Width/5;
        _budgetCategoryDisplay.Columns[2].Width = _budgetCategoryDisplay.ClientSize.Width/5;
        _budgetCategoryDisplay.Columns[3].Width = _budgetCategoryDisplay.ClientSize.Width/5;
        _budgetCategoryDisplay.Columns[4].Width = _budgetCategoryDisplay.ClientSize.Width/5;
    }
    private void ListTypeChange(object sender, EventArgs args)
    {
        if (_typeSelector.Text == "Transactions")
        {
            _transactionDisplay.Visible = true;
            _wantListDisplay.Visible = false;
            _haveListDisplay.Visible = false;
            _toHaveItem.Visible = false;
            _budgetCategoryDisplay.Visible = false;
            _affordableItems.Visible = false;
            _affordableLabel.Visible = false;
        }
        else if (_typeSelector.Text == "Want List")
        {
            _transactionDisplay.Visible = false;
            _wantListDisplay.Visible = true;
            _haveListDisplay.Visible = false;
            _wantListDisplay.Columns[0].Width = _wantListDisplay.ClientSize.Width/3;
            _wantListDisplay.Columns[1].Width = _wantListDisplay.ClientSize.Width/3;
            _wantListDisplay.Columns[2].Width = _wantListDisplay.ClientSize.Width/3;
            _toHaveItem.Visible = true;
            _budgetCategoryDisplay.Visible = false;
            _affordableItems.Visible = true;
            _affordableLabel.Visible = true;
        }
        else if (_typeSelector.Text == "Have List")
        {
            _transactionDisplay.Visible = false;
            _wantListDisplay.Visible = false;
            _haveListDisplay.Visible = true;
            _toHaveItem.Visible = false;
            _budgetCategoryDisplay.Visible = false;
            _affordableItems.Visible = false;
            _affordableLabel.Visible = false;
        }
        else if(_typeSelector.Text=="Budget Categories")
        {
            _transactionDisplay.Visible = false;
            _wantListDisplay.Visible = false;
            _haveListDisplay.Visible = false;
            _toHaveItem.Visible = false;
            _budgetCategoryDisplay.Visible = true;
            _affordableItems.Visible = false;
            _affordableLabel.Visible = false;
            
        }
        WindowResize(new object(), new EventArgs());

    }
    private void Update(object sender, EventArgs args)
    {
        string type = _objectTypeSelector.Text;
        if (type == "Item")
        {
        }
    }
    private void WantItemSelected(object sender, EventArgs args)
    {
        if (_wantListDisplay.SelectedItems.Count > 0)
        {
            _toHaveItem.Enabled = true;
        }
        else
        {
            _toHaveItem.Enabled = false;
        }
    }
    private void TypeChange(object sender, EventArgs args)
    {
        Update(sender,args);
        string selectedItem = _objectTypeSelector.Text;
        if (selectedItem == "Choose a type")
        {
            _nameEntry.Visible = false;
            _submitButton.Visible = false;
            _itemTypeSelector.Visible = false;
            _memoEntry.Visible = false;
            _costEntry.Visible = true;
            _budgetCategorySelector.Visible = false;
            _prioritySelector.Visible = false;
            _costLabel.Visible = false;
        }
        else if(selectedItem == "Item")
        {
            _nameEntry.Visible = true;
            _itemTypeSelector.Visible = true;
            _memoEntry.Visible = false;
            _costEntry.Visible = true;
            _budgetCategorySelector.Visible = false;
            _submitButton.Visible = true;
            _prioritySelector.Visible = false;
            _costLabel.Visible = true;
        }
        else if(selectedItem == "Budget Category")
        {
            _costLabel.Visible = true;
            _nameEntry.Visible = true;
            _memoEntry.Visible = false;
            _itemTypeSelector.Visible = false;
            _prioritySelector.Visible = false;
            _costEntry.Visible = true;
            _submitButton.Visible = true;
            _budgetCategorySelector.Visible = false;
        }
        else if (selectedItem == "Transaction")
        {
                _nameEntry.Visible = true;
                _prioritySelector.Visible = false;
                _memoEntry.Visible = true;
                _budgetCategorySelector.Visible = true;
                _submitButton.Visible = true;
                _itemTypeSelector.Visible = false;
                _costEntry.Visible = true;
                _costLabel.Visible = true;
             
             }
        }
    private void ItemTypeChange(object sender, EventArgs e)
    {
        if (_itemTypeSelector.Text == "Want")
        {
        _prioritySelector.Visible = true;
        }
        else
        {
         _prioritySelector.Visible = false;   
        }
    }
    public void ButtonPress(object sender, EventArgs args)
    {
        bool operationCompleted = false;
        
        while (!operationCompleted)
        {
            try        
            {
                if (sender == _submitButton)
                {
                    Submit();
                }
                else if (sender == _saveButton)
                {
                    SaveData();
                }
                else if(sender == _loadButton)
                {
                    LoadData();
                }
                else if(sender == _toHaveItem)
                {
                    WantToHave();
                }
                else if(sender == _affordableItems)
                {
                    if (_affordableItems.Checked)
                    {
                        ChangeWantList(_userData.GetWantList().GetAffordableItems(_userData.GetSpendableBalance()));
                    }
                    else
                    {
                        ChangeWantList(_userData.GetWantList().GetItemList());
                    }
                }
                operationCompleted = true;
            }
            catch (Exception error)
            {
                if (!(error==_criticalException))
                {
                    DialogResult result = MessageBox.Show($"An error has occurred: {error.Message}\n Source:{error.Source}","Error",MessageBoxButtons.AbortRetryIgnore); 
                    if (result == DialogResult.Abort)
                    {
                        throw;
                    } 
                    else if(result == DialogResult.Ignore)
                    {
                        operationCompleted = true;
                    }
                    else if(result == DialogResult.Retry)
                    {
                        operationCompleted = false;
                    }

                }
                else
                {
                    throw;
                }
            }
        }
    }
    public void Submit()
    {
        string type = _objectTypeSelector.Text;
        if (type == "Item")
        {

            if(_itemTypeSelector.Text == "Want")
            {
                CreateWantItem();
            }
            else if(_itemTypeSelector.Text == "Have")
            {
                CreateHaveItem();
            }
        }
        else if(type == "Transaction")
        {
            CreateTransaction();
        }
        else if(type == "Budget Category")
        {
            CreateBudgetItem();
        }
        ClearInputs();
    }

    public void SaveData()
    {
        using (SaveFileDialog saveDialog = new SaveFileDialog())
        {
            saveDialog.Filter =_fileManager.GetFilter();
            if (saveDialog.ShowDialog(this) == DialogResult.OK)
            {
                _fileManager.Save(saveDialog.FileName,_userData);
            }
            
        }

       
    }
    public void LoadData()
    {
        try
        {
            using (OpenFileDialog loadDialog = new OpenFileDialog())
            {
                loadDialog.Filter = _fileManager.GetFilter();
                if (loadDialog.ShowDialog(this) == DialogResult.OK)
                {
                    _userData=_fileManager.Load(loadDialog.FileName);
                }
            }
            
            _wantListDisplay.BeginUpdate();
            _haveListDisplay.BeginUpdate();
            _transactionDisplay.BeginUpdate();
            _budgetCategoryDisplay.BeginUpdate();
            _budgetCategorySelector.BeginUpdate();
            ClearAll();
            foreach (WantedItem wantedItem in _userData.GetWantList().GetItemList())
            {
                _wantListDisplay.Items.Add(wantedItem.GetDisplayVersion());
            }
            foreach(HaveItem haveItem in _userData.GetHaveList().GetItemList())
            {
                _haveListDisplay.Items.Add(haveItem.GetDisplayVersion());
            }
            foreach (Transaction transaction in _userData.GetTransactionList())
            {
                _transactionDisplay.Items.Add(transaction.GetDisplayVersion());
            }
            foreach (BudgetCategory category in _userData.GetBudget().GetBudgetCategories())
            {
                if (category.GetName() == "Payment")
                {
                    _budgetCategorySelector.Items.Add("Income");
                }
                else if (category.GetName() == "Uncategorized")
                {
                    
                }
                else
                {
                    _budgetCategoryDisplay.Items.Add(category.GetDisplayVersion());
                    _budgetCategorySelector.Items.Add(category.GetName());
                }
            }
            _currentBalanceLabel.Text=$"${_userData.GetCurrentBalance()}";
            _wantListDisplay.EndUpdate();
            _haveListDisplay.EndUpdate();
            _transactionDisplay.EndUpdate();
            _budgetCategoryDisplay.EndUpdate();
            _budgetCategorySelector.EndUpdate();
        }
        catch (Exception)
        {
            throw;
        }


    }
    public void UpdateBudgetCategoryDisplay()
    {
            _budgetCategoryDisplay.BeginUpdate();
            _budgetCategoryDisplay.Items.Clear();
            foreach (BudgetCategory category in _userData.GetBudget().GetBudgetCategories())
            {
                if (category.GetName() != "Payment"&&category.GetName()!="Uncategorized")
                _budgetCategoryDisplay.Items.Add(category.GetDisplayVersion());
            }
            _budgetCategoryDisplay.EndUpdate();
    }
    public void ChangeWantList(List<Item> items)
    {
        _wantListDisplay.BeginUpdate();
        _wantListDisplay.Items.Clear();
        foreach (Item item in items)
        {
            _wantListDisplay.Items.Add(item.GetDisplayVersion());
        }
        _wantListDisplay.EndUpdate();
    }
    public void ClearInputs()
    {
        _nameEntry.Clear();
        _memoEntry.Clear();
        _costEntry.Value = 0;
        _budgetCategorySelector.SelectedIndex = 0;
        _itemTypeSelector.SelectedIndex = 0;
        _objectTypeSelector.SelectedIndex = 0;
        _prioritySelector.SelectedIndex = 0;
    }
    public void ClearLists()
    {
        _transactionDisplay.Items.Clear();
        _wantListDisplay.Items.Clear();
        _haveListDisplay.Items.Clear();
        _budgetCategoryDisplay.Items.Clear();
        _budgetCategorySelector.Items.Clear();
    }
    public void ClearAll()
    {
        ClearInputs();
        ClearLists();
    }
    public void CreateWantItem()
    {
        string name = _nameEntry.Text;
        float price = (float)_costEntry.Value;
        bool priority = "High Priority"==_prioritySelector.Text;
        WantedItem wantedItem = new WantedItem(name,price,priority);
        _wantListDisplay.Items.Add(_userData.AddWantItem(wantedItem));
        
        
    }
    public void CreateHaveItem()
    {
        string name = _nameEntry.Text;
        float price = (float)_costEntry.Value;
        HaveItem haveItem = new HaveItem(name,price);
        _haveListDisplay.Items.Add(_userData.AddHaveItem(haveItem));
    }
    public void CreateTransaction()
    {
        string name = _nameEntry.Text;
        float price = (float)_costEntry.Value;
        string memo = _memoEntry.Text;
        bool type = _transactionType=="Deposit";
        BudgetCategory budgetCategory = _userData.GetBudgetCategory(_budgetCategorySelector.Text);
        Transaction transaction = new Transaction(name, price, memo,type,budgetCategory);
        _transactionDisplay.Items.Add(_userData.AddTransaction(transaction));
        if (_userData.GetCurrentBalance()<0)
        {
            _currentBalanceLabel.Text = $"-${_userData.GetCurrentBalance()/-1}";
        }
        else
        {
            _currentBalanceLabel.Text = $"${_userData.GetCurrentBalance()}";
        }
        UpdateBudgetCategoryDisplay();
    }
    public void CreateBudgetItem()
    {
        string name = _nameEntry.Text;
        float price = (float)_costEntry.Value;
        BudgetCategory budgetCategory = new BudgetCategory(name,price);
        _userData.AddBudgetCategory(budgetCategory);
        _budgetCategoryDisplay.Items.Add(budgetCategory.GetDisplayVersion());
        _budgetCategorySelector.Items.Add(name);
    }
    public void EnforceRules()
    {
        foreach (Control control in _windowLayout.Controls)
        {
            control.KeyPress += EnforceBlockList;
        }
    }
    public void EnforceBlockList(object sender, KeyPressEventArgs args)
    {
        char [] forbiddenChars = new char[]{'|','^'};
        if (forbiddenChars.Contains(args.KeyChar))
        {
            args.Handled = true;
            _statusLabel.Text = $"{args.KeyChar} is not allowed.";
        }

    }
    public void WantToHave()
    {
        if (_wantListDisplay.SelectedItems.Count>0)
        {
            ListViewItem selectedRow=_wantListDisplay.SelectedItems[0];
            string name = selectedRow.Text;
            WantedItem item = _userData.FindWantItemByName(name);
            _wantListDisplay.Items.Remove(selectedRow);
            _userData.RemoveWantItem(item);
            HaveItem newHaveItem = item.ToHaveItem();
            _haveListDisplay.Items.Add(newHaveItem.GetDisplayVersion());
            _userData.AddHaveItem(newHaveItem);
            MessageBox.Show($"Item {name} sucessfully moved.","Want Item Moved",MessageBoxButtons.OK);
        }
    }
    
}