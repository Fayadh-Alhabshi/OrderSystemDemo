using DeliveryApp.Models.Orders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryApp.Models.Users
{
    internal abstract class Person
    {
        public string name {  get; set; }
        [EmailAddress]
        public string email { get; set; }
        public int age { get; set; }
        //public Order Order { get; set; }
        public Person(string name,
            string email,
            int age)
        {
            this.name = name;
            this.email = email;
            this.age = age;
            //this.Order = order;
        }

        public virtual string ShowInfo()
        {
            return $"Name: {this.name}\n" +
                $"Email: {this.email}\n" +
                $"Age: {this.age}\n";
        }



    }
}
