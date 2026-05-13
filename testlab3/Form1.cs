using System;
using System.Windows.Forms;

namespace ClientManager2
{
    public partial class Form1 : Form
    {
        private ClientManager clientManager;

        public Form1()
        {
            InitializeComponent();
            clientManager = new ClientManager();
            UpdateClientsList();
            UpdateCategoryComboBoxes();
        }

        private void UpdateCategoryComboBoxes()
        {
            categoryComboBox.Items.Clear();
            filterComboBox.Items.Clear();
            filterComboBox.Items.Add("Все");

            foreach (var cat in clientManager.Categories)
            {
                categoryComboBox.Items.Add(cat);
                filterComboBox.Items.Add(cat);
            }

            categoryComboBox.SelectedIndex = 0;
            filterComboBox.SelectedIndex = 0;
        }

        private void addCategoryButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(newCategoryTextBox.Text))
            {
                MessageBox.Show("Введите название категории!");
                return;
            }
            clientManager.AddCategor(newCategoryTextBox.Text.Trim());
            newCategoryTextBox.Clear();
            UpdateCategoryComboBoxes();
        }

        private void filterButton_Click(object sender, EventArgs e)
        {
            string selected = filterComboBox.SelectedItem?.ToString() ?? "Все";
            var results = clientManager.FilterByCategor(selected);
            clientsListBox.Items.Clear();
            foreach (var client in results)
                clientsListBox.Items.Add($"[{client.Category}] {client.Name} - {client.Email} ({client.Phone})");
        }

        private void UpdateClientsList()
        {
            clientsListBox.Items.Clear();
            foreach (var client in clientManager.Clients)
            {
                clientsListBox.Items.Add($"[{client.Category}] {client.Name} - {client.Email} ({client.Phone})");
            }
        }

        private void AddClientButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(nameTextBox.Text) || string.IsNullOrEmpty(emailTextBox.Text)
            || string.IsNullOrEmpty(phoneTextBox.Text) || string.IsNullOrEmpty(addressTextBox.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            Client newClient = new Client(nameTextBox.Text, emailTextBox.Text, phoneTextBox.Text, addressTextBox.Text, categoryComboBox.SelectedItem?.ToString() ?? "Без категории");
            try
            {
                clientManager.AddClient(newClient);
                nameTextBox.Clear();
                emailTextBox.Clear();
                phoneTextBox.Clear();
                addressTextBox.Clear();
                UpdateClientsList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RemoveClientButton_Click(object sender, EventArgs e)
        {
            if (clientsListBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите клиента для удаления!");
                return;
            }

            int index = clientsListBox.SelectedIndex;
            Client clientToRemove = clientManager.Clients[index];

            try
            {
                clientManager.RemoveClient(clientToRemove);
                UpdateClientsList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(searchTextBox.Text))
            {
                UpdateClientsList();
                return;
            }
            var searchResults = clientManager.SearchClients(searchTextBox.Text);
            clientsListBox.Items.Clear();
            foreach (var client in searchResults)
            {
                clientsListBox.Items.Add($"{client.Name} - {client.Email} ({client.Phone})");
            }
        }


    }
}