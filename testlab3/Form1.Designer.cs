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
            this.SuspendLayout();

            // labelName
            this.labelName.Text = "Имя:";
            this.labelName.Location = new System.Drawing.Point(10, 0);
            this.labelName.AutoSize = true;

            // labelEmail
            this.labelEmail.Text = "Email:";
            this.labelEmail.Location = new System.Drawing.Point(170, 0);
            this.labelEmail.AutoSize = true;

            // labelPhone
            this.labelPhone.Text = "Телефон:";
            this.labelPhone.Location = new System.Drawing.Point(330, 0);
            this.labelPhone.AutoSize = true;

            // labelAddress
            this.labelAddress.Text = "Адрес:";
            this.labelAddress.Location = new System.Drawing.Point(10, 55);
            this.labelAddress.AutoSize = true;

            // labelSearch
            this.labelSearch.Text = "Поиск:";
            this.labelSearch.Location = new System.Drawing.Point(10, 100);
            this.labelSearch.AutoSize = true;

            // nameTextBox
            this.nameTextBox.Location = new System.Drawing.Point(10, 15);
            this.nameTextBox.Width = 150;

            // emailTextBox
            this.emailTextBox.Location = new System.Drawing.Point(170, 15);
            this.emailTextBox.Width = 150;

            // phoneTextBox
            this.phoneTextBox.Location = new System.Drawing.Point(330, 15);
            this.phoneTextBox.Width = 100;

            // addressTextBox
            this.addressTextBox.Location = new System.Drawing.Point(10, 70);
            this.addressTextBox.Width = 450;
            this.addressTextBox.Multiline = true;

            // addClientButton
            this.addClientButton.Location = new System.Drawing.Point(10, 145);
            this.addClientButton.Text = "Добавить";
            this.addClientButton.Width = 100;
            this.addClientButton.Click += new System.EventHandler(this.AddClientButton_Click);

            // removeClientButton
            this.removeClientButton.Location = new System.Drawing.Point(120, 145);
            this.removeClientButton.Text = "Удалить";
            this.removeClientButton.Width = 100;
            this.removeClientButton.Click += new System.EventHandler(this.RemoveClientButton_Click);

            // searchTextBox
            this.searchTextBox.Location = new System.Drawing.Point(10, 115);
            this.searchTextBox.Width = 200;

            // searchButton
            this.searchButton.Location = new System.Drawing.Point(220, 113);
            this.searchButton.Text = "Искать";
            this.searchButton.Width = 80;
            this.searchButton.Click += new System.EventHandler(this.SearchButton_Click);

            // clientsListBox
            this.clientsListBox.Location = new System.Drawing.Point(10, 175);
            this.clientsListBox.Width = 450;
            this.clientsListBox.Height = 200;

            // Form1
            this.Text = "Управление клиентами";
            this.Width = 500;
            this.Height = 400;
            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                    this.labelName,    this.nameTextBox,
                    this.labelEmail,   this.emailTextBox,
                    this.labelPhone,   this.phoneTextBox,
                    this.labelAddress, this.addressTextBox,
                    this.addClientButton,
                    this.removeClientButton,
                    this.labelSearch,  this.searchTextBox,
                    this.searchButton,
                    this.clientsListBox
            });

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}