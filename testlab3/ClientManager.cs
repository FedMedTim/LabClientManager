using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ClientManager2
{
    public class ClientManager
    {
        public List<string> Categories { get; private set; }
        private const string CategoriesFilePath = "categories.txt";

        public List<Client> Clients { get; private set; }

        public ClientManager()
        {
            Clients = new List<Client>();
            LoadClients();
            Categories = new List<string> { "Без категории" };
            LoadCategories();
        }

        public void AddClient(Client client)
        {
            if (client == null)
            {
                throw new ArgumentNullException(nameof(client));
            }
            Clients.Add(client);
            SaveClients();
        }

        public void RemoveClient(Client client)
        {
            if (client == null)
            {
                throw new ArgumentNullException(nameof(client));
            }
            Clients.Remove(client);
            SaveClients();
        }

        public List<Client> SearchClients(string query)
        {
            return Clients.Where(c => c.Name.Contains(query) || c.Email.Contains(query) ||
            c.Phone.Contains(query) || c.Address.Contains(query)).ToList();
        }

        private void SaveClients()
        {
            File.WriteAllLines("clients.txt", Clients.Select(c =>
            $"{c.Name}|{c.Email}|{c.Phone}|{c.Address}|{c.Category}"));
        }

        private void LoadClients()
        {
            if (File.Exists("clients.txt"))
            {
                var lines = File.ReadAllLines("clients.txt");
                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length >= 4)
                    {
                        string categor = parts.Length == 5 ? parts[4] : "Без категории";
                        Clients.Add(new Client(parts[0], parts[1], parts[2], parts[3], categor));
                    }
                }
            }
        }
        public void AddCategor(string categor)
        {
            if (string.IsNullOrWhiteSpace(categor)) return;  //скип и порбелы, скип всего
            if (!Categories.Contains(categor))
            {
                Categories.Add(categor);
                SaveCategories();
            }
        }

        public List<Client> FilterByCategor(string categor)
        {
            if (categor == "Все")
                return new List<Client>(Clients);
            return Clients.Where(c => c.Category == categor).ToList();
        }

        private void SaveCategories()
        {
            File.WriteAllLines(CategoriesFilePath, Categories);
        }

        private void LoadCategories()
        {
            if (!File.Exists(CategoriesFilePath)) return;
            foreach (var line in File.ReadAllLines(CategoriesFilePath))
                if (!Categories.Contains(line))
                    Categories.Add(line);
        }
    }
}