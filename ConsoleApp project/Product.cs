namespace ConsoleApp_project
{
    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public Product(int id, string name, int categoryId, decimal price, int stock)
        {
            Id = id;
            Name = name;
            CategoryId = categoryId;
            Price = price;
            Stock = stock;
        }
    }
}