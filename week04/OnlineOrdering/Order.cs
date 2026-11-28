namespace OnlineOrdering;

public class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
        _products = new List<Product>();
    }

    public Customer GetCustomer() => _customer;
    public void SetCustomer(Customer customer) => _customer = customer;
    public List<Product> GetProducts() => new List<Product>(_products);
    public void AddProduct(Product product) => _products.Add(product);

    public double GetTotalCost()
    {
        double productTotal = _products.Sum(product => product.GetTotalCost());
        double shippingCost = _customer.IsInUSA() ? 5.00 : 35.00;
        return productTotal + shippingCost;
    }

    public string GetPackingLabel()
    {
        string label = "PACKING LABEL\n";
        foreach (Product product in _products)
        {
            label += $"{product.GetName()} (Product ID: {product.GetProductId()})\n";
        }
        return label.TrimEnd();
    }

    public string GetShippingLabel()
    {
        return $"SHIPPING LABEL\n{_customer.GetName()}\n{_customer.GetAddress().GetAddressString()}";
    }
}
