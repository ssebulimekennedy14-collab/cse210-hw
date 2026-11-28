namespace OnlineOrdering;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: Customer in the USA
        Address address1 = new Address("123 Main Street", "Seattle", "Washington", "USA");
        Customer customer1 = new Customer("Jordan Lee", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Mouse", "M-100", 25.50, 2));
        order1.AddProduct(new Product("Keyboard", "K-205", 48.00, 1));
        order1.AddProduct(new Product("USB-C Cable", "C-310", 9.99, 3));

        // Order 2: Customer outside the USA
        Address address2 = new Address("45 Garden Road", "Kampala", "Central Region", "Uganda");
        Customer customer2 = new Customer("Amina Nsubuga", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Notebook", "N-401", 4.75, 5));
        order2.AddProduct(new Product("Pen Set", "P-502", 12.25, 2));

        DisplayOrder(order1, 1);
        DisplayOrder(order2, 2);
    }

    private static void DisplayOrder(Order order, int orderNumber)
    {
        Console.WriteLine($"========== ORDER {orderNumber} ==========");
        Console.WriteLine(order.GetPackingLabel());
        Console.WriteLine();
        Console.WriteLine(order.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine($"Total Price: ${order.GetTotalCost():F2}");
        Console.WriteLine();
    }
}
