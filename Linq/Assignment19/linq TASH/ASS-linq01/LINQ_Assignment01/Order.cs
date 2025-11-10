using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Assignment01
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public double Total { get; set; }

        public Order() { }

        public Order(int orderID, DateTime orderDate, double total)
        {
            Id = orderID;
            OrderDate = orderDate;
            Total = total;
        }

        public override string ToString()
            => $"Order Id: {Id}, Date: {OrderDate.ToShortDateString()}, Total: {Total}";
    }
}
