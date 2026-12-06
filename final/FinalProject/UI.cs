using System.CodeDom;
using System.Transactions;

public class UI:Form
{
    private Label _titleLabel= new Label();
    private Label _currentBalanceLabel=new Label();
    private Label _statusLabel=new Label();
    private UserData _userData= new UserData();
    private ListView _transactionDisplay= new ListView();
    private ListView _budgetCategoryDisplay=new ListView();
    private ListView _wantListDisplay= new ListView();
    private ListView _haveListDisplay= new ListView();
    private ComboBox _objectTypeSelector= new ComboBox();
    private ComboBox _itemTypeSelector= new ComboBox();
    private ComboBox _typeSelector= new ComboBox();
    private ComboBox _transactionTypeSelector=new ComboBox();
    private ComboBox _budgetCategorySelector= new ComboBox();
    private ComboBox _prioritySelector= new ComboBox();
    private TextBox _nameEntry= new TextBox();
    private TextBox _memoEntry= new TextBox();
    private NumericUpDown _costEntry= new NumericUpDown();
    private Button _submitButton= new Button();
    private FileManager _fileManager= new FileManager();
    private Button _saveButton= new Button();
    private Button _loadButton= new Button();
    private TableLayoutPanel _windowLayout= new TableLayoutPanel();
    public UI()
    {
        Text="Asset Manager";
        Size=new Size(1000,600);
        AutoSize=false;
        StartPosition=FormStartPosition.CenterScreen;
        
        _windowLayout.Dock=DockStyle.Fill;
        _windowLayout.AutoSize=false;
        _windowLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _windowLayout.GrowStyle=TableLayoutPanelGrowStyle.AddRows;
        _windowLayout.AutoSize=true;
        _windowLayout.AutoSizeMode=AutoSizeMode.GrowAndShrink;
        
        _titleLabel.Dock=DockStyle.Fill;
        _titleLabel.AutoSize=true;
        _titleLabel.Text="Asset Manager";
        _titleLabel.TextAlign=ContentAlignment.TopCenter;
        _titleLabel.Font= new Font(_titleLabel.Font.FontFamily,15f);
        _currentBalanceLabel.Dock=DockStyle.Fill;
        _currentBalanceLabel.AutoSize=true;
        _currentBalanceLabel.Text="$0.00";
        _currentBalanceLabel.TextAlign=ContentAlignment.TopCenter;
        _currentBalanceLabel.Font= new Font(_titleLabel.Font.FontFamily,13f);
        _objectTypeSelector.Dock=DockStyle.Fill;
        _objectTypeSelector.AllowDrop=true;
        _objectTypeSelector.Items.Add("Choose a type");
        _objectTypeSelector.SelectedIndex=0;
        _objectTypeSelector.Items.Add("Item");
        _objectTypeSelector.Items.Add("Transaction");
        _objectTypeSelector.Items.Add("Budget Category");
        _objectTypeSelector.DropDownStyle=ComboBoxStyle.DropDownList;
        _objectTypeSelector.SelectedIndexChanged+=TypeChange;
        _itemTypeSelector.Items.Add("Choose a type");
        _itemTypeSelector.Items.Add("Want");
        _itemTypeSelector.Dock=DockStyle.Fill;
        _itemTypeSelector.Items.Add("Have");
        _itemTypeSelector.SelectedIndex=0;;
        _itemTypeSelector.SelectedIndexChanged+=ItemTypeChange;
        _nameEntry.Dock=DockStyle.Fill;
        _nameEntry.AcceptsReturn=false;
        _nameEntry.AcceptsTab=false;
        _nameEntry.PlaceholderText="Name";
        _nameEntry.TextChanged+=Update;
        _memoEntry.PlaceholderText="Memo";
        _memoEntry.TextChanged+=Update;
        _memoEntry.AcceptsReturn=false;
        _memoEntry.Dock=DockStyle.Fill;
        _submitButton.Dock=DockStyle.Fill;
        _submitButton.AutoSize=true;
        _submitButton.Text="Submit";
        _submitButton.Click+=ButtonPress;
        _saveButton.Click+=ButtonPress;
        _saveButton.Dock=DockStyle.Fill;
        _saveButton.AutoSize=true;
        _saveButton.Text="Save";
        _loadButton.Dock=DockStyle.Fill;
        _loadButton.Click+=ButtonPress;
        _loadButton.Text="Load";
        _loadButton.AutoSize=true;
        _budgetCategorySelector.Dock=DockStyle.Fill;
        _budgetCategorySelector.DropDownStyle=ComboBoxStyle.DropDownList;
        _budgetCategorySelector.Items.Add("Select a budget category");
        _budgetCategorySelector.Items.Add("Uncategorized");
        _budgetCategorySelector.SelectedIndex=0;
        _budgetCategorySelector.SelectedIndexChanged+=Update;
        _prioritySelector.DropDownStyle=ComboBoxStyle.DropDownList;
        _prioritySelector.Dock=DockStyle.Fill;
        _prioritySelector.Items.Add("Select Priority");
        _prioritySelector.Items.Add("High Priority");
        _prioritySelector.Items.Add("Low Priority");
        _prioritySelector.SelectedIndex=0;
        _prioritySelector.SelectedIndexChanged+=Update;
        _statusLabel.Dock=DockStyle.Fill;
        _statusLabel.TextAlign=ContentAlignment.BottomCenter;
        _costEntry.Dock=DockStyle.Fill;
        _costEntry.ValueChanged+=Update;
        _costEntry.DecimalPlaces=2;
        _costEntry.Maximum=1000000;
        _costEntry.ThousandsSeparator=true;
        _itemTypeSelector.DropDownStyle=ComboBoxStyle.DropDownList;
        _typeSelector.DropDownStyle=ComboBoxStyle.DropDownList;
        _typeSelector.Items.Add("Transactions");
        _typeSelector.Items.Add("Want List");
        _typeSelector.Items.Add("Have List");
        _typeSelector.SelectedIndex=0;
        _typeSelector.SelectedIndexChanged+=ListTypeChange;
        _typeSelector.Dock=DockStyle.Fill;
        _transactionDisplay.Dock=DockStyle.Fill;
        _transactionTypeSelector.Dock=DockStyle.Fill;
        _transactionTypeSelector.Items.Add("Choose a transaction type");
        _transactionTypeSelector.Items.Add("Deposit");
        _transactionTypeSelector.Items.Add("Withdrawl");
        _transactionTypeSelector.SelectedIndex=0;
        _transactionTypeSelector.DropDownStyle=ComboBoxStyle.DropDownList;
        _haveListDisplay.Dock=DockStyle.Fill;
        _haveListDisplay.View=View.Details;
        _haveListDisplay.Columns.Add("Name");
        _haveListDisplay.Columns.Add("Price");
        _haveListDisplay.Columns[0].Width=_haveListDisplay.ClientSize.Width/2;
        _haveListDisplay.Columns[1].Width=_haveListDisplay.ClientSize.Width/2;
        _wantListDisplay.Columns.Add("Name",_wantListDisplay.ClientSize.Width/3);
        _wantListDisplay.Columns.Add("Price",_wantListDisplay.ClientSize.Width/3);
        _wantListDisplay.Columns.Add("Priority",_wantListDisplay.ClientSize.Width/3);
        _wantListDisplay.View=View.Details;
        _haveListDisplay.HeaderStyle=ColumnHeaderStyle.Nonclickable;
        _wantListDisplay.Dock=DockStyle.Fill;
        _wantListDisplay.FullRowSelect=true;
        _haveListDisplay.FullRowSelect=true;
        _transactionDisplay.View=View.Details;
        _transactionDisplay.Columns.Add("Name",_transactionDisplay.ClientSize.Width/4);
        _transactionDisplay.Columns.Add("Memo",_transactionDisplay.ClientSize.Width/4);
        _transactionDisplay.Columns.Add("Amount",_transactionDisplay.ClientSize.Width/4);
        _transactionDisplay.Columns.Add("Budget Category",_transactionDisplay.ClientSize.Width/4);
        _transactionDisplay.FullRowSelect=true;
        _itemTypeSelector.Visible=false;
        _nameEntry.Visible=false;
        _memoEntry.Visible=false;
        _budgetCategorySelector.Visible=false;
        _transactionTypeSelector.Visible=false;
        _prioritySelector.Visible=false;
        _costEntry.Visible=false;
        _submitButton.Visible=false;
        _wantListDisplay.Visible=false;
        _haveListDisplay.Visible=false;
        _windowLayout.Controls.Add(_titleLabel);
        _windowLayout.Controls.Add(_currentBalanceLabel);
        _windowLayout.Controls.Add(_objectTypeSelector);
        _windowLayout.Controls.Add(_itemTypeSelector);
        _windowLayout.Controls.Add(_nameEntry);
        _windowLayout.Controls.Add(_memoEntry);
        _windowLayout.Controls.Add(_budgetCategorySelector);
        _windowLayout.Controls.Add(_transactionTypeSelector);
        _windowLayout.Controls.Add(_prioritySelector);
        _windowLayout.Controls.Add(_costEntry);
        _windowLayout.Controls.Add(_submitButton);
        _windowLayout.Controls.Add(_saveButton);
        _windowLayout.Controls.Add(_loadButton);
        _windowLayout.Controls.Add(_typeSelector);
        _windowLayout.Controls.Add(_transactionDisplay);
        _windowLayout.Controls.Add(_wantListDisplay);
        _windowLayout.Controls.Add(_haveListDisplay);
        _windowLayout.Controls.Add(_statusLabel);
        Controls.Add(_windowLayout);
        AllowTransparency=true;
        Resize+=new EventHandler(WindowResize);
        FeatureManager();
        WindowResize(new object(), new EventArgs());

    }
    private void FeatureManager()
    {
        _loadButton.Enabled=false;
        _saveButton.Enabled=false;
    }
    private void WindowResize(object sender, EventArgs args)
    {
        _wantListDisplay.Columns[0].Width=_wantListDisplay.ClientSize.Width/3;
        _wantListDisplay.Columns[1].Width=_wantListDisplay.ClientSize.Width/3;
        _wantListDisplay.Columns[2].Width=_wantListDisplay.ClientSize.Width/3;
        _haveListDisplay.Columns[0].Width=_haveListDisplay.ClientSize.Width/2;
        _haveListDisplay.Columns[1].Width=_haveListDisplay.ClientSize.Width/2;
        _transactionDisplay.Columns[0].Width=_transactionDisplay.ClientSize.Width/4;
        _transactionDisplay.Columns[1].Width=_transactionDisplay.ClientSize.Width/4;
        _transactionDisplay.Columns[2].Width=_transactionDisplay.ClientSize.Width/4;
        _transactionDisplay.Columns[3].Width=_transactionDisplay.ClientSize.Width/4;
    }
    private void ListTypeChange(object sender, EventArgs args)
    {
        if (_typeSelector.Text=="Transactions:")
        {
            _transactionDisplay.Visible=true;
            _wantListDisplay.Visible=false;
            _haveListDisplay.Visible=false;
            _statusLabel.Text="Transactions";
        }
        else if (_typeSelector.Text=="Want List")
        {
            _transactionDisplay.Visible=false;
            _wantListDisplay.Visible=true;
            _haveListDisplay.Visible=false;
            _statusLabel.Text="Want";
            _wantListDisplay.Columns[0].Width=_wantListDisplay.ClientSize.Width/3;
            _wantListDisplay.Columns[1].Width=_wantListDisplay.ClientSize.Width/3;
            _wantListDisplay.Columns[2].Width=_wantListDisplay.ClientSize.Width/3;
        }
        else if (_typeSelector.Text=="Have List")
        {
            _transactionDisplay.Visible=false;
            _wantListDisplay.Visible=false;
            _haveListDisplay.Visible=true;
            _statusLabel.Text="Have";
        }
    }
    private void Update(object sender, EventArgs args)
    {
        string type=_objectTypeSelector.Text;
        if (type=="Item")
        {
            
        }
    }
    private void TypeChange(object sender, EventArgs args)
    {
        Update(sender,args);
        string selectedItem=_objectTypeSelector.Text;
        if (selectedItem=="Choose a type")
        {
            _nameEntry.Visible=false;
            _submitButton.Visible=false;
            _itemTypeSelector.Visible=false;
            _memoEntry.Visible=false;
            _costEntry.Visible=true;
            _budgetCategorySelector.Visible=false;
            _prioritySelector.Visible=false;
            _transactionTypeSelector.Visible=false;
        }
        else if(selectedItem=="Item")
        {
            _nameEntry.Visible=true;
            _itemTypeSelector.Visible=true;
            _memoEntry.Visible=false;
            _costEntry.Visible=true;
            _budgetCategorySelector.Visible=false;
            _submitButton.Visible=true;
            _prioritySelector.Visible=false;
            _transactionTypeSelector.Visible=false;
        }
        else if(selectedItem=="Budget Category")
        {
            _nameEntry.Visible=true;
            _memoEntry.Visible=false;
            _itemTypeSelector.Visible=false;
            _prioritySelector.Visible=false;
            _costEntry.Visible=true;
            _budgetCategorySelector.Visible=false;
            _transactionTypeSelector.Visible=false;
        }
        else if (selectedItem=="Transaction")
        {
                _nameEntry.Visible=true;
                _prioritySelector.Visible=false;
                _memoEntry.Visible=true;
                _budgetCategorySelector.Visible=true;
                _submitButton.Visible=true;
                _itemTypeSelector.Visible=false;
                _costEntry.Visible=true;
                _transactionTypeSelector.Visible=true;
             
             }
        }
    private void ItemTypeChange(object sender, EventArgs e)
    {
        if (_itemTypeSelector.Text=="Want")
        {
        _submitButton.Visible=false;
        _prioritySelector.Visible=true;
        _submitButton.Visible=true;
        }
        else
        {
         _prioritySelector.Visible=false;   
        }
    }
    public void ButtonPress(object sender, EventArgs args)
    {
        try
        {
            if (sender==_submitButton)
            {
                Submit();
            }
            else if (sender==_saveButton)
            {
                SaveData();
            }
            else if(sender==_loadButton)
            {
                LoadData();
            }
        }
        catch (Exception error)
        {
            _statusLabel.Text=error.Message;
        }
    }
    public void Submit()
    {
        string type=_objectTypeSelector.Text;
        _nameEntry.Clear();
        _memoEntry.Clear();
        _costEntry.Value=0;
        _budgetCategorySelector.SelectedIndex=0;
        _itemTypeSelector.SelectedIndex=0;
        _objectTypeSelector.SelectedIndex=0;
        _prioritySelector.SelectedIndex=0;
        if (type=="Item")
        {

            if(_itemTypeSelector.Text=="Want")
            {
                CreateWantItem();
            }
            else if(_itemTypeSelector.Text=="Have")
            {
                CreateHaveItem();
            }
        }
        else if(type=="Transaction")
        {
            CreateTransaction();
        }
        else if(type=="Budget Category")
        {
            CreateBudgetItem();
        }
    }

    public void SaveData()
    {
        throw new NotImplementedException();
    }
    public void LoadData()
    {
        throw new NotImplementedException();
    }

    public void CreateWantItem()
    {
        string name=_nameEntry.Text;
        float price=(float)_costEntry.Value;
        bool priority="High Priority"==_prioritySelector.Text;
        WantedItem wantedItem= new WantedItem(name,price,priority);
        _wantListDisplay.Items.Add(_userData.AddWantItem(wantedItem));
        
        
    }
    public void CreateHaveItem()
    {
        string name=_nameEntry.Text;
        float price=(float)_costEntry.Value;
        HaveItem haveItem= new HaveItem(name,price);
        _haveListDisplay.Items.Add(_userData.AddHaveItem(haveItem));
    }
    public void CreateTransaction()
    {
        string name=_nameEntry.Text;
        float price=(float)_costEntry.Value;
        string memo=_memoEntry.Text;
        bool type=true;
        BudgetCategory budgetCategory=_userData.GetBudgetCategory(_budgetCategorySelector.Text);
        Transaction transaction=new Transaction(name, price, memo,type,budgetCategory);
        _transactionDisplay.Items.Add(_userData.AddTransaction(transaction));
        _currentBalanceLabel.Text=$"${_userData.GetCurrentBalance()}";
    }
    public void CreateBudgetItem()
    {
        string name=_nameEntry.Text;
        float price=(float)_costEntry.Value;
        BudgetCategory budgetCategory=new BudgetCategory(name,price);
        _userData.AddBudgetCategory(budgetCategory);
        _budgetCategorySelector.Items.Add(name);
    }
    
}