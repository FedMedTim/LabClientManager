using System;

namespace ClientManager2
{
    public class Client
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Category { get; set; }


        public Client(string name, string email, string phone, string address, string category = "Без категории")
        {
            Name = name;
            Email = email;
            Phone = phone;
            Address = address;
            Category = category;
        }
    }
}