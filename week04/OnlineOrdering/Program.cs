
using System;

class Program
{
    static void Main(string[] args)
    {
        // First customer and address
        Address address1 = new Address(
            "123 Main Street",
            "Dallas",
            "Texas",
            "USA"
        );

        Customer customer1 = new Customer("John Smith", address1);

        // First order
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Laptop", "P101", 800, 1));
        order1.AddProduct(new Product("Mouse", "P102", 25, 2));
        order1.AddProduct(new Product("Keyboard", "P103", 45, 1));

        // Second customer and address
        Address address2 = new Address(
            "15 Allen Avenue",
            "Ikeja",
            "Lagos",
            "Nigeria"
        );

        Customer customer2 = new Customer("Mary Johnson", address2);

        // Second order
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Phone", "P201", 500, 1));
        order2.AddProduct(new Product("Headphones", "P202", 60, 2));
        order2.AddProduct(new Product("Phone Case", "P203", 15, 3));

        // Display first order
        Console.WriteLine("========== ORDER 1 ==========");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order1.GetTotalCost():F2}");

        // Display second order
        Console.WriteLine("\n========== ORDER 2 ==========");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order2.GetTotalCost():F2}");
    }
}
