using ConsoleApp_project;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ConsoleApp_project
{
    class FileManager
    {
        private const string UsersFile = "users.txt";
        private const string CategoriesFile = "categories.txt";
        private const string ProductsFile = "products.txt";
        private const string OrdersFile = "orders.txt";

        public static void InitializeFiles()
        {
            if (!File.Exists(UsersFile))
            {
                File.WriteAllText(UsersFile, "1|admin|admin123|Admin\n");
            }
            if (!File.Exists(CategoriesFile))
            {
                File.WriteAllText(CategoriesFile, "");
            }
            if (!File.Exists(ProductsFile))
            {
                File.WriteAllText(ProductsFile, "");
            }
            if (!File.Exists(OrdersFile))
            {
                File.WriteAllText(OrdersFile, "");
            }
        }

        public static List<User> LoadUsers()
        {
            var users = new List<User>();
            if (!File.Exists(UsersFile)) return users;

            foreach (var line in File.ReadAllLines(UsersFile))
            {
                var parts = line.Split('|');
                if (parts.Length == 4)
                {
                    users.Add(new User(int.Parse(parts[0]), parts[1], parts[2], parts[3]));
                }
            }
            return users;
        }

        public static void SaveUsers(List<User> users)
        {
            var lines = users.Select(u => $"{u.Id}|{u.Username}|{u.Password}|{u.Role}");
            File.WriteAllLines(UsersFile, lines);
        }

        public static List<Category> LoadCategories()
        {
            var categories = new List<Category>();
            if (!File.Exists(CategoriesFile)) return categories;

            foreach (var line in File.ReadAllLines(CategoriesFile))
            {
                var parts = line.Split('|');
                if (parts.Length == 2)
                {
                    categories.Add(new Category(int.Parse(parts[0]), parts[1]));
                }
            }
            return categories;
        }

        public static void SaveCategories(List<Category> categories)
        {
            var lines = categories.Select(c => $"{c.Id}|{c.Name}");
            File.WriteAllLines(CategoriesFile, lines);
        }

        public static List<Product> LoadProducts()
        {
            var products = new List<Product>();
            if (!File.Exists(ProductsFile)) return products;

            foreach (var line in File.ReadAllLines(ProductsFile))
            {
                var parts = line.Split('|');
                if (parts.Length == 5)
                {
                    products.Add(new Product(
                        int.Parse(parts[0]),
                        parts[1],
                        int.Parse(parts[2]),
                        decimal.Parse(parts[3]),
                        int.Parse(parts[4])
                    ));
                }
            }
            return products;
        }

        public static void SaveProducts(List<Product> products)
        {
            var lines = products.Select(p => $"{p.Id}|{p.Name}|{p.CategoryId}|{p.Price}|{p.Stock}");
            File.WriteAllLines(ProductsFile, lines);
        }

        public static void SaveOrder(Order order)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"ORDER|{order.Id}|{order.CustomerName}|{order.OrderDate:yyyy-MM-dd HH:mm:ss}|{order.PaymentMethod}");
            foreach (var item in order.Items)
            {
                sb.AppendLine($"ITEM|{item.ProductId}|{item.ProductName}|{item.Quantity}|{item.Price}|{item.Total}");
            }
            sb.AppendLine("END");
            File.AppendAllText(OrdersFile, sb.ToString());
        }
    }
}