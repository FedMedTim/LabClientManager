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
            this.SuspendLayout();

            // nameTextBox
            this.nameTextBox.Location = new System.Drawing.Point(10, 10);
            this.nameTextBox.Width = 150;

            // emailTextBox
            this.emailTextBox.Location = new System.Drawing.Point(170, 10);
            this.emailTextBox.Width = 150;

            // phoneTextBox
            this.phoneTextBox.Location = new System.Drawing.Point(330, 10);
            this.phoneTextBox.Width = 100;

            // addressTextBox
            this.addressTextBox.Location = new System.Drawing.Point(10, 40);
            this.addressTextBox.Width = 450;
            this.addressTextBox.Multiline = true;

            // addClientButton
            this.addClientButton.Location = new System.Drawing.Point(10, 80);
            this.addClientButton.Text = "Добавить";
            this.addClientButton.Width = 100;
            this.addClientButton.Click += new System.EventHandler(this.AddClientButton_Click);

            // removeClientButton
            this.removeClientButton.Location = new System.Drawing.Point(120, 80);
            this.removeClientButton.Text = "Удалить";
            this.removeClientButton.Width = 100;
            this.removeClientButton.Click += new System.EventHandler(this.RemoveClientButton_Click);

            // searchTextBox
            this.searchTextBox.Location = new System.Drawing.Point(10, 110);
            this.searchTextBox.Width = 200;

            // searchButton
            this.searchButton.Location = new System.Drawing.Point(220, 110);
            this.searchButton.Text = "Искать";
            this.searchButton.Width = 80;
            this.searchButton.Click += new System.EventHandler(this.SearchButton_Click);

            // clientsListBox
            this.clientsListBox.Location = new System.Drawing.Point(10, 140);
            this.clientsListBox.Width = 450;
            this.clientsListBox.Height = 200;

            // Form1
            this.Text = "Управление клиентами";
            this.Width = 500;
            this.Height = 400;
            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.nameTextBox,
                this.emailTextBox,
                this.phoneTextBox,
                this.addressTextBox,
                this.addClientButton,
                this.removeClientButton,
                this.searchTextBox,
                this.searchButton,
                this.clientsListBox
            });

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}