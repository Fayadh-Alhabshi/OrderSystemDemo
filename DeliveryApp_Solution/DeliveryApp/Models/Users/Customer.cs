using DeliveryApp.Models.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryApp.Models.Users
{
    internal class Customer : Person
    {
        public Customer(string name,
            string email,
            int age) :
            base(name, email, age)
        {
        }
        public override string ShowInfo()
        {
            return base.ShowInfo() + $"User Type: Customer";
        }
    }
}
