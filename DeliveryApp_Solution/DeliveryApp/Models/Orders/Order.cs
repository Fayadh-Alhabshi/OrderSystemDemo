using DeliveryApp.Models.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryApp.Models.Orders
{
    internal class Order
    {
        public int Id { get; set; }
        public string Resturant { get; set; }
        public string Address { get; set; }
        public Driver Driver { get; set; }
        public Customer Customer { get; set; }
        public OrderStatus Status { get; set; }
        public Order(int id,
            string resturant,
            string address,
            Driver driver,
            Customer customer,
            OrderStatus status)
        {
            Id = id;
            Resturant = resturant;
            Address = address;
            Driver = driver;
            Customer = customer;
            this.Status = status;
        }
        

    }
}
