using DeliveryApp.Models.Orders;
using DeliveryApp.Models.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryApp.Models
{
    internal class OrderingSystem
    {
        public List<Customer> Customers=new List<Customer>();
        public List<Driver> Drivers=new List<Driver>();
        public List<Order> Orders=new List<Order>();

        public OrderingSystem(Customer customer,
            Driver driver,
            Order order)
        {
            this.Customers.Add(customer);
            this.Drivers.Add(driver);
            this.Orders.Add(order);
        }
        public void AddCustomer(Customer customer)
        {
            this.Customers.Add(customer);
            Console.WriteLine("Customer added");
        }
        public void AddDriver(Driver driver)
        {
            this.Drivers.Add(driver);
            Console.WriteLine("Driver added");
        }

        public void DisplayCustomers()
        {
            Console.WriteLine("\n########### Customers List ###########\n");
            foreach (Customer customer in this.Customers)
            {
                Console.WriteLine(customer.ShowInfo());
            }
        }
        public void DisplayDrivers()
        {
            Console.WriteLine("\n########### Drivers List ###########\n");
            foreach(Driver driver in this.Drivers)
            {
                Console.WriteLine(driver.ShowInfo());
            }
        }
        public void DisplayOrders()
        {
            Console.WriteLine("\n\n########### Orders List ###########\n\n");
            foreach (Order order in this.Orders)
            {
                Console.WriteLine($"Order ID: {order.Id}\n" +
                    $"Customer:{order.Customer.ShowInfo()}\n" +
                    $"Driver: {order.Driver.ShowInfo()}\n" +
                    $"Status: {order.Status}");
            }
        }
        public void ChangeOrderStatus(Customer customer, OrderStatus status)
        {
            foreach (Order order in this.Orders)
            {
                if (order.Customer == customer)
                {
                    order.Status = status;
                    Console.WriteLine($"Order: {order.Id} status has been changed to {status}");
                }
            }

        }
    }
}
