namespace ClientManager2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.TextBox phoneTextBox;
        private System.Windows.Forms.TextBox addressTextBox;
        private System.Windows.Forms.Button addClientButton;
        private System.Windows.Forms.Button removeClientButton;
        private System.Windows.Forms.TextBox searchTextBox;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.ListBox clientsListBox;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.Label labelPhone;
        private System.Windows.Forms.Label labelAddress;
        private System.Windows.Forms.Label labelSearch;
        public System.Windows.Forms.ComboBox categoryComboBox;
        public System.Windows.Forms.ComboBox filterComboBox;
        public System.Windows.Forms.Button addCategoryButton;
        public System.Windows.Forms.Button filterButton;
        public System.Windows.Forms.TextBox newCategoryTextBox;
        public System.Windows.Forms.Label labelCategory;
        public System.Windows.Forms.Label labelFilter;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.phoneTextBox = new System.Windows.Forms.TextBox();
            this.addressTextBox = new System.Windows.Forms.TextBox();
            this.addClientButton = new System.Windows.Forms.Button();
            this.removeClientButton = new System.Windows.Forms.Button();
            this.searchTextBox = new System.Windows.Forms.TextBox();
            this.searchButton = new System.Windows.Forms.Button();
            this.clientsListBox = new System.Windows.Forms.ListBox();
            this.labelName = new System.Windows.Forms.Label();
            this.labelEmail = new System.Windows.Forms.Label();
            this.labelPhone = new System.Windows.Forms.Label();
            this.labelAddress = new System.Windows.Forms.Label();
            this.labelSearch = new System.Windows.Forms.Label();
            this.categoryComboBox = new System.Windows.Forms.ComboBox();
            this.filterComboBox = new System.Windows.Forms.ComboBox();
            this.addCategoryButton = new System.Windows.Forms.Button();
            this.filterButton = new System.Windows.Forms.Button();
            this.newCategoryTextBox = new System.Windows.Forms.TextBox();
            this.labelCategory = new System.Windows.Forms.Label();
            this.labelFilter = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // nameTextBox
            // 
            this.nameTextBox.Location = new System.Drawing.Point(10, 15);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(150, 20);
            this.nameTextBox.TabIndex = 1;
            // 
            // emailTextBox
            // 
            this.emailTextBox.Location = new System.Drawing.Point(170, 15);
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(150, 20);
            this.emailTextBox.TabIndex = 3;
            // 
            // phoneTextBox
            // 
            this.phoneTextBox.Location = new System.Drawing.Point(330, 15);
            this.phoneTextBox.Name = "phoneTextBox";
            this.phoneTextBox.Size = new System.Drawing.Size(100, 20);
            this.phoneTextBox.TabIndex = 5;
            // 
            // addressTextBox
            // 
            this.addressTextBox.Location = new System.Drawing.Point(10, 56);
            this.addressTextBox.Multiline = true;
            this.addressTextBox.Name = "addressTextBox";
            this.addressTextBox.Size = new System.Drawing.Size(450, 20);
            this.addressTextBox.TabIndex = 7;
            // 
            // addClientButton
            // 
            this.addClientButton.Location = new System.Drawing.Point(233, 99);
            this.addClientButton.Name = "addClientButton";
            this.addClientButton.Size = new System.Drawing.Size(227, 21);
            this.addClientButton.TabIndex = 8;
            this.addClientButton.Text = "Добавить";
            this.addClientButton.Click += new System.EventHandler(this.AddClientButton_Click);
            // 
            // removeClientButton
            // 
            this.removeClientButton.Location = new System.Drawing.Point(13, 188);
            this.removeClientButton.Name = "removeClientButton";
            this.removeClientButton.Size = new System.Drawing.Size(104, 23);
            this.removeClientButton.TabIndex = 9;
            this.removeClientButton.Text = "Удалить";
            this.removeClientButton.Click += new System.EventHandler(this.RemoveClientButton_Click);
            // 
            // searchTextBox
            // 
            this.searchTextBox.Location = new System.Drawing.Point(13, 162);
            this.searchTextBox.Name = "searchTextBox";
            this.searchTextBox.Size = new System.Drawing.Size(200, 20);
            this.searchTextBox.TabIndex = 11;
            // 
            // searchButton
            // 
            this.searchButton.Location = new System.Drawing.Point(223, 160);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(80, 23);
            this.searchButton.TabIndex = 12;
            this.searchButton.Text = "Искать";
            this.searchButton.Click += new System.EventHandler(this.SearchButton_Click);
            // 
            // clientsListBox
            // 
            this.clientsListBox.Location = new System.Drawing.Point(10, 344);
            this.clientsListBox.Name = "clientsListBox";
            this.clientsListBox.Size = new System.Drawing.Size(450, 199);
            this.clientsListBox.TabIndex = 21;
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(10, 1);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(32, 13);
            this.labelName.TabIndex = 0;
            this.labelName.Text = "Имя:";
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Location = new System.Drawing.Point(170, 1);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(35, 13);
            this.labelEmail.TabIndex = 2;
            this.labelEmail.Text = "Email:";
            // 
            // labelPhone
            // 
            this.labelPhone.AutoSize = true;
            this.labelPhone.Location = new System.Drawing.Point(330, 1);
            this.labelPhone.Name = "labelPhone";
            this.labelPhone.Size = new System.Drawing.Size(55, 13);
            this.labelPhone.TabIndex = 4;
            this.labelPhone.Text = "Телефон:";
            // 
            // labelAddress
            // 
            this.labelAddress.AutoSize = true;
            this.labelAddress.Location = new System.Drawing.Point(10, 41);
            this.labelAddress.Name = "labelAddress";
            this.labelAddress.Size = new System.Drawing.Size(41, 13);
            this.labelAddress.TabIndex = 6;
            this.labelAddress.Text = "Адрес:";
            // 
            // labelSearch
            // 
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(13, 147);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(42, 13);
            this.labelSearch.TabIndex = 10;
            this.labelSearch.Text = "Поиск:";
            // 
            // categoryComboBox
            // 
            this.categoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.categoryComboBox.Location = new System.Drawing.Point(10, 99);
            this.categoryComboBox.Name = "categoryComboBox";
            this.categoryComboBox.Size = new System.Drawing.Size(200, 21);
            this.categoryComboBox.TabIndex = 17;
            // 
            // filterComboBox
            // 
            this.filterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.filterComboBox.Location = new System.Drawing.Point(13, 308);
            this.filterComboBox.Name = "filterComboBox";
            this.filterComboBox.Size = new System.Drawing.Size(200, 21);
            this.filterComboBox.TabIndex = 19;
            // 
            // addCategoryButton
            // 
            this.addCategoryButton.Location = new System.Drawing.Point(219, 257);
            this.addCategoryButton.Name = "addCategoryButton";
            this.addCategoryButton.Size = new System.Drawing.Size(130, 23);
            this.addCategoryButton.TabIndex = 15;
            this.addCategoryButton.Text = "Добавить категорию";
            this.addCategoryButton.Click += new System.EventHandler(this.addCategoryButton_Click);
            // 
            // filterButton
            // 
            this.filterButton.Location = new System.Drawing.Point(219, 306);
            this.filterButton.Name = "filterButton";
            this.filterButton.Size = new System.Drawing.Size(100, 23);
            this.filterButton.TabIndex = 20;
            this.filterButton.Text = "Фильтровать";
            this.filterButton.Click += new System.EventHandler(this.filterButton_Click);
            // 
            // newCategoryTextBox
            // 
            this.newCategoryTextBox.Location = new System.Drawing.Point(13, 257);
            this.newCategoryTextBox.Name = "newCategoryTextBox";
            this.newCategoryTextBox.Size = new System.Drawing.Size(200, 20);
            this.newCategoryTextBox.TabIndex = 14;
            // 
            // labelCategory
            // 
            this.labelCategory.AutoSize = true;
            this.labelCategory.Location = new System.Drawing.Point(10, 81);
            this.labelCategory.Name = "labelCategory";
            this.labelCategory.Size = new System.Drawing.Size(107, 13);
            this.labelCategory.TabIndex = 16;
            this.labelCategory.Text = "Категория клиента:";
            // 
            // labelFilter
            // 
            this.labelFilter.AutoSize = true;
            this.labelFilter.Location = new System.Drawing.Point(10, 292);
            this.labelFilter.Name = "labelFilter";
            this.labelFilter.Size = new System.Drawing.Size(120, 13);
            this.labelFilter.TabIndex = 18;
            this.labelFilter.Text = "Фильтр по категории:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 242);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 13);
            this.label1.TabIndex = 22;
            this.label1.Text = "Создание категории";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(484, 555);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.labelEmail);
            this.Controls.Add(this.emailTextBox);
            this.Controls.Add(this.labelPhone);
            this.Controls.Add(this.phoneTextBox);
            this.Controls.Add(this.labelAddress);
            this.Controls.Add(this.addressTextBox);
            this.Controls.Add(this.addClientButton);
            this.Controls.Add(this.removeClientButton);
            this.Controls.Add(this.labelSearch);
            this.Controls.Add(this.searchTextBox);
            this.Controls.Add(this.searchButton);
            this.Controls.Add(this.newCategoryTextBox);
            this.Controls.Add(this.addCategoryButton);
            this.Controls.Add(this.labelCategory);
            this.Controls.Add(this.categoryComboBox);
            this.Controls.Add(this.labelFilter);
            this.Controls.Add(this.filterComboBox);
            this.Controls.Add(this.filterButton);
            this.Controls.Add(this.clientsListBox);
            this.Name = "Form1";
            this.Text = "Управление клиентами";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        public System.Windows.Forms.Label label1;
    }
}