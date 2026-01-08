
namespace ConsoleApp_project
{
    struct OrderItem
    {
        public int ProductId;
        public string ProductName;
        public int Quantity;
        public decimal Price;
        public decimal Total;

        public OrderItem(int id, string name, int qty, decimal price)
        {
            ProductId = id;
            ProductName = name;
            Quantity = qty;
            Price = price;
            Total = qty * price;
        }
    }
}