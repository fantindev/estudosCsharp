using System;
using System.Collections.Generic;
using System.Text;

namespace Pratica_Enum_e_Comp.Entities
{
    internal class Customer
    {
        

        public string Name { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

     
        public Customer(string name, string email, string phone)
        {
            Name = name;
            Email = email;
            Phone = phone;
        }

        public override string ToString()
        {
            return $"Customer: {Name} - {Email} - {Phone}";
        }
    }
}
