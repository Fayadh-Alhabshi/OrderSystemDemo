using DeliveryApp.Models;
using DeliveryApp.Models.Orders;
using DeliveryApp.Models.Users;

namespace DeliveryApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Customer c1 = new Customer("fayadh", "potato@gmail.com", 27);

            Driver d1 = new Driver("MrMR", "MR@gmail.com", 99);

            Order o1 = new Order(1, "shawarma land", "bait al MR",d1, c1, OrderStatus.Pending);
            OrderingSystem order1 = new OrderingSystem(c1, d1,o1);

            order1.DisplayDrivers();
            order1.DisplayCustomers();
            order1.DisplayOrders();
            Console.WriteLine("\n\n##### Changing order status #####");
            order1.ChangeOrderStatus(c1, OrderStatus.OnTheWay);
            Console.WriteLine("##### Changing order status #####");
            order1.DisplayOrders();
        }
    }
}
