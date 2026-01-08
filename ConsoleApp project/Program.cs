using ConsoleApp_project;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConsoleApp_project
{
    class Program
    {
        static List<User> users = new List<User>();
        static List<Category> categories = new List<Category>();
        static List<Product> products = new List<Product>();
        static User currentUser = null;
        static int orderIdCounter = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            FileManager.InitializeFiles();
            LoadData();

            while (true)
            {
                if (currentUser == null)
                {
                    LoginMenu();
                }
                else
                {
                    MainMenu();
                }
            }
        }

        static void LoadData()
        {
            users = FileManager.LoadUsers();
            categories = FileManager.LoadCategories();
            products = FileManager.LoadProducts();
        }

        static void LoginMenu()
        {
            Console.Clear();
            Console.WriteLine("===== Warehouse Management System =====");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Exit");
            Console.Write("Select: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Login();
                    break;
                case "2":
                    Environment.Exit(0);
                    break;
            }
        }

        static void Login()
        {
            Console.Clear();
            Console.WriteLine("===== Login =====");
            Console.Write("Username: ");
            string username = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            currentUser = users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (currentUser == null)
            {
                Console.WriteLine("Invalid username or password");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine($"Welcome {currentUser.Username}");
                Console.ReadKey();
            }
        }

        static void MainMenu()
        {
            Console.Clear();
            Console.WriteLine($"===== User: {currentUser.Username} - Role: {currentUser.Role} =====");
            Console.WriteLine("1. Categories Management");
            Console.WriteLine("2. Products Management");
            Console.WriteLine("3. Point of Sale (POS)");
            Console.WriteLine("4. Reports");

            if (currentUser.Role == "Admin")
            {
                Console.WriteLine("5. Employees Management");
            }

            Console.WriteLine("0. Logout");
            Console.Write("Select: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ManageCategories();
                    break;
                case "2":
                    ManageProducts();
                    break;
                case "3":
                    PointOfSale();
                    break;
                case "4":
                    Reports();
                    break;
                case "5":
                    if (currentUser.Role == "Admin")
                        ManageEmployees();
                    break;
                case "0":
                    currentUser = null;
                    break;
            }
        }

        static void ManageCategories()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Categories Management =====");
                Console.WriteLine("1. View Categories");
                Console.WriteLine("2. Add Category");
                Console.WriteLine("3. Delete Category");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewCategories();
                        break;
                    case "2":
                        AddCategory();
                        break;
                    case "3":
                        DeleteCategory();
                        break;
                    case "0":
                        return;
                }
            }
        }

        static void ViewCategories()
        {
            Console.Clear();
            Console.WriteLine("===== Categories =====");
            if (categories.Count == 0)
            {
                Console.WriteLine("No categories available");
            }
            else
            {
                foreach (var cat in categories)
                {
                    Console.WriteLine($"ID: {cat.Id} - Name: {cat.Name}");
                }
            }
            Console.ReadKey();
        }

        static void AddCategory()
        {
            Console.Clear();
            Console.WriteLine("===== Add Category =====");
            Console.Write("Category Name: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Invalid name");
                Console.ReadKey();
                return;
            }

            int newId = categories.Count > 0 ? categories.Max(c => c.Id) + 1 : 1;
            categories.Add(new Category(newId, name));
            FileManager.SaveCategories(categories);
            Console.WriteLine("Category added successfully");
            Console.ReadKey();
        }

        static void DeleteCategory()
        {
            Console.Clear();
            Console.WriteLine("===== Delete Category =====");
            Console.Write("Category ID: ");
            string input = Console.ReadLine();

            if (!Validator.IsValidNumber(input))
            {
                Console.WriteLine("Invalid number");
                Console.ReadKey();
                return;
            }

            int id = int.Parse(input);
            var category = categories.FirstOrDefault(c => c.Id == id);

            if (category != null)
            {
                categories.Remove(category);
                FileManager.SaveCategories(categories);
                Console.WriteLine("Category deleted successfully");
            }
            else
            {
                Console.WriteLine("Category not found");
            }
            Console.ReadKey();
        }

        static void ManageProducts()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Products Management =====");
                Console.WriteLine("1. View Products");
                Console.WriteLine("2. Add Product");
                Console.WriteLine("3. Edit Product");
                Console.WriteLine("4. Delete Product");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewProducts();
                        break;
                    case "2":
                        AddProduct();
                        break;
                    case "3":
                        EditProduct();
                        break;
                    case "4":
                        DeleteProduct();
                        break;
                    case "0":
                        return;
                }
            }
        }

        static void ViewProducts()
        {
            Console.Clear();
            Console.WriteLine("===== Products =====");
            if (products.Count == 0)
            {
                Console.WriteLine("No products available");
            }
            else
            {
                foreach (var p in products)
                {
                    var catName = categories.FirstOrDefault(c => c.Id == p.CategoryId)?.Name ?? "Unknown";
                    Console.WriteLine($"ID: {p.Id} | {p.Name} | Category: {catName} | Price: {p.Price} | Stock: {p.Stock}");
                }
            }
            Console.ReadKey();
        }

        static void AddProduct()
        {
            Console.Clear();
            Console.WriteLine("===== Add Product =====");

            Console.Write("Product Name: ");
            string name = Console.ReadLine();

            Console.Write("Category ID: ");
            string catInput = Console.ReadLine();

            Console.Write("Price: ");
            string priceInput = Console.ReadLine();

            Console.Write("Stock Quantity: ");
            string stockInput = Console.ReadLine();

            try
            {
                if (!Validator.IsValidNumber(catInput))
                    throw new InvalidInputException("Invalid category ID");

                if (!Validator.IsValidDecimal(priceInput))
                    throw new InvalidInputException("Invalid price");

                if (!Validator.IsValidNumber(stockInput))
                    throw new InvalidInputException("Invalid quantity");

                int categoryId = int.Parse(catInput);
                decimal price = decimal.Parse(priceInput);
                int stock = int.Parse(stockInput);

                int newId = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1;
                products.Add(new Product(newId, name, categoryId, price, stock));
                FileManager.SaveProducts(products);
                Console.WriteLine("Product added successfully");
            }
            catch (InvalidInputException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void EditProduct()
        {
            Console.Clear();
            Console.WriteLine("===== Edit Product =====");
            Console.Write("Product ID: ");
            string input = Console.ReadLine();

            if (!Validator.IsValidNumber(input))
            {
                Console.WriteLine("Invalid number");
                Console.ReadKey();
                return;
            }

            int id = int.Parse(input);
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                Console.WriteLine("Product not found");
                Console.ReadKey();
                return;
            }

            Console.Write($"New Price ({product.Price}): ");
            string priceInput = Console.ReadLine();
            Console.Write($"New Stock ({product.Stock}): ");
            string stockInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(priceInput) && Validator.IsValidDecimal(priceInput))
                product.Price = decimal.Parse(priceInput);

            if (!string.IsNullOrWhiteSpace(stockInput) && Validator.IsValidNumber(stockInput))
                product.Stock = int.Parse(stockInput);

            FileManager.SaveProducts(products);
            Console.WriteLine("Product updated successfully");
            Console.ReadKey();
        }

        static void DeleteProduct()
        {
            Console.Clear();
            Console.WriteLine("===== Delete Product =====");
            Console.Write("Product ID: ");
            string input = Console.ReadLine();

            if (!Validator.IsValidNumber(input))
            {
                Console.WriteLine("Invalid number");
                Console.ReadKey();
                return;
            }

            int id = int.Parse(input);
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                products.Remove(product);
                FileManager.SaveProducts(products);
                Console.WriteLine("Product deleted successfully");
            }
            else
            {
                Console.WriteLine("Product not found");
            }
            Console.ReadKey();
        }

        static void PointOfSale()
        {
            ShoppingCart cart = new ShoppingCart();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Point of Sale (POS) =====");
                Console.WriteLine("1. Add Product to Cart");
                Console.WriteLine("2. View Cart");
                Console.WriteLine("3. Remove Product from Cart");
                Console.WriteLine("4. Complete Order");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddToCart(cart);
                        break;
                    case "2":
                        ViewCart(cart);
                        break;
                    case "3":
                        RemoveFromCart(cart);
                        break;
                    case "4":
                        CompleteOrder(cart);
                        return;
                    case "0":
                        return;
                }
            }
        }

        static void AddToCart(ShoppingCart cart)
        {
            Console.Clear();
            Console.WriteLine("===== Available Products =====");
            foreach (var p in products)
            {
                Console.WriteLine($"ID: {p.Id} | {p.Name} | Price: {p.Price} | Stock: {p.Stock}");
            }

            Console.Write("\nProduct ID: ");
            string idInput = Console.ReadLine();
            Console.Write("Quantity: ");
            string qtyInput = Console.ReadLine();

            try
            {
                if (!Validator.IsValidNumber(idInput) || !Validator.IsValidNumber(qtyInput))
                    throw new InvalidInputException("Invalid inputs");

                int id = int.Parse(idInput);
                int qty = int.Parse(qtyInput);

                var product = products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                    throw new InvalidInputException("Product not found");

                cart.AddToCart(product, qty);
                Console.WriteLine("Product added to cart");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void ViewCart(ShoppingCart cart)
        {
            Console.Clear();
            Console.WriteLine("===== Shopping Cart =====");
            var items = cart.GetItems();
            if (items.Count == 0)
            {
                Console.WriteLine("Cart is empty");
            }
            else
            {
                decimal total = 0;
                foreach (var item in items)
                {
                    Console.WriteLine($"{item.ProductName} | Qty: {item.Quantity} | Price: {item.Price} | Total: {item.Total}");
                    total += item.Total;
                }
                Console.WriteLine($"\nGrand Total: {total:F2}");
            }
            Console.ReadKey();
        }

        static void RemoveFromCart(ShoppingCart cart)
        {
            Console.Write("Product ID to remove: ");
            string input = Console.ReadLine();

            if (Validator.IsValidNumber(input))
            {
                cart.RemoveFromCart(int.Parse(input));
                Console.WriteLine("Product removed");
            }
            Console.ReadKey();
        }

        static void CompleteOrder(ShoppingCart cart)
        {
            var items = cart.GetItems();
            if (items.Count == 0)
            {
                Console.WriteLine("Cart is empty");
                Console.ReadKey();
                return;
            }

            Console.Write("Customer Name: ");
            string customerName = Console.ReadLine();

            Console.Write("Payment Method (Cash/Card): ");
            string paymentMethod = Console.ReadLine();

            Order order = new Order(orderIdCounter++, customerName);
            foreach (var item in items)
            {
                order.Items.Add(item);
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                {
                    product.Stock -= item.Quantity;
                }
            }

            order.ProcessPayment(paymentMethod);
            FileManager.SaveProducts(products);
            FileManager.SaveOrder(order);

            Console.Clear();
            Console.WriteLine(order.GenerateInvoice());
            Console.WriteLine("\nOrder completed successfully!");
            Console.ReadKey();
        }

        static void Reports()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Reports =====");
                Console.WriteLine("1. Monthly Orders Report");
                Console.WriteLine("2. Customer Invoices Report");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        MonthlyReport();
                        break;
                    case "2":
                        CustomerReport();
                        break;
                    case "0":
                        return;
                }
            }
        }

        static void MonthlyReport()
        {
            Console.Clear();
            Console.WriteLine("===== Monthly Report =====");
            Console.Write("Enter Month (1-12): ");
            string monthInput = Console.ReadLine();
            Console.Write("Enter Year: ");
            string yearInput = Console.ReadLine();

            if (!Validator.IsValidNumber(monthInput) || !Validator.IsValidNumber(yearInput))
            {
                Console.WriteLine("Invalid inputs");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nThis feature requires reading and analyzing orders file");
            Console.WriteLine("Can be developed by reading orders.txt file and calculating totals");
            Console.ReadKey();
        }

        static void CustomerReport()
        {
            Console.Clear();
            Console.WriteLine("===== Customer Invoices =====");
            Console.Write("Customer Name: ");
            string customerName = Console.ReadLine();

            Console.WriteLine("\nThis feature requires searching in orders file");
            Console.WriteLine("Can be developed by reading orders.txt file and searching for customer");
            Console.ReadKey();
        }

        static void ManageEmployees()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Employees Management =====");
                Console.WriteLine("1. View Employees");
                Console.WriteLine("2. Add Employee");
                Console.WriteLine("3. Delete Employee");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewEmployees();
                        break;
                    case "2":
                        AddEmployee();
                        break;
                    case "3":
                        DeleteEmployee();
                        break;
                    case "0":
                        return;
                }
            }
        }

        static void ViewEmployees()
        {
            Console.Clear();
            Console.WriteLine("===== Employees =====");
            foreach (var user in users)
            {
                Console.WriteLine($"ID: {user.Id} | Username: {user.Username} | Role: {user.Role}");
            }
            Console.ReadKey();
        }

        static void AddEmployee()
        {
            Console.Clear();
            Console.WriteLine("===== Add Employee =====");
            Console.Write("Username: ");
            string username = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();
            Console.Write("Role (Admin/Employee): ");
            string role = Console.ReadLine();

            try
            {
                if (!Validator.IsValidUsername(username))
                    throw new InvalidInputException("Invalid username");

                if (!Validator.IsValidPassword(password))
                    throw new InvalidInputException("Password is too short");

                int newId = users.Max(u => u.Id) + 1;
                users.Add(new User(newId, username, password, role));
                FileManager.SaveUsers(users);
                Console.WriteLine("Employee added successfully");
            }
            catch (InvalidInputException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void DeleteEmployee()
        {
            Console.Clear();
            Console.WriteLine("===== Delete Employee =====");
            Console.Write("Employee ID: ");
            string input = Console.ReadLine();

            if (!Validator.IsValidNumber(input))
            {
                Console.WriteLine("Invalid number");
                Console.ReadKey();
                return;
            }

            int id = int.Parse(input);
            var employee = users.FirstOrDefault(u => u.Id == id && u.Username != "admin");

            if (employee != null)
            {
                users.Remove(employee);
                FileManager.SaveUsers(users);
                Console.WriteLine("Employee deleted successfully");
            }
            else
            {
                Console.WriteLine("Employee not found or cannot delete admin");
            }
            Console.ReadKey();
        }
    }
}