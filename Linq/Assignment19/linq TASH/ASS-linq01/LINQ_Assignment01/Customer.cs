using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Assignment01
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Region { get; set; }
        public Order[] Orders { get; set; }

        public Customer()
        {
            Orders = new Order[0];
        }

        public Customer(int customerID, string customerName)
        {
            Id = customerID;
            Name = customerName;
            Orders = new Order[10];
        }

        public override string ToString()
            => $"{Id}, {Name}, {Address}, {City}, {PostalCode}, {Country}, {Phone}, {Fax}";
    }
}
