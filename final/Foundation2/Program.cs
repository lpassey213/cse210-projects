using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 Main Street",
            "Rexburg",
            "ID",
            "USA"
        );

        Customer customer1 = new Customer("Liamm Passey", address1);

        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Keyboard", "K100", 30, 1));
        order1.AddProduct(new Product("Mouse", "M200", 15, 2));

        Address address2 = new Address(
            "45 Maple Road",
            "Toronto",
            "Ontario",
            "Canada"
        );

        Customer customer2 = new Customer("Alex Smith", address2);

        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Monitor", "MO300", 150, 1));
        order2.AddProduct(new Product("Desk Lamp", "DL400", 25, 2));

        order1.DisplayOrder();
        order2.DisplayOrder();
    }
}