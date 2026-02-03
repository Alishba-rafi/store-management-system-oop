using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
namespace ConsoleStoreApp
{
    // Interface for abstraction
    interface IStorable
    {
        void DisplayInfo();
    }

    // Product class with encapsulation
    class Product : IStorable
    {
        public int ID;
        public string Name;
        public decimal Price;

        public void DisplayInfo()
        {
            Console.WriteLine(ID + "\t" + Name + "\t$" + Price);
        }
    }

    // User class
    class User
    {
        public string Username;
        public string Password;
        public List<Order> OrderHistory = new List<Order>();
    }

    class CartItem
    {
        public Product Product;
        public int Quantity;
    }

    class Cart
    {
        public List<CartItem> Items = new List<CartItem>();

        public void Add(Product product, int quantity)
        {
            bool found = false;
            foreach (CartItem item in Items)
            {
                if (item.Product.ID == product.ID)
                {
                    item.Quantity += quantity;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                CartItem newItem = new CartItem();
                newItem.Product = product;
                newItem.Quantity = quantity;
                Items.Add(newItem);
            }
        }

        public void View()
        {
            if (Items.Count == 0)
            {
                Console.WriteLine("Cart is empty.\n");
                return;
            }

            decimal total = 0;
            foreach (CartItem item in Items)
            {
                decimal itemTotal = item.Product.Price * item.Quantity;
                Console.WriteLine(item.Product.Name + " x " + item.Quantity + " = $" + itemTotal);
                total += itemTotal;
            }

            Console.WriteLine("Total: $" + total + "\n");
        }

        public void Clear()
        {
            Items.Clear();
        }
    }

    class Order
    {
        public List<CartItem> Items;
        public DateTime OrderDate;
        public decimal TotalAmount;
    }

    // Inheritance: Base class for user service
    class UserService
    {
        protected string connectionString = "Data Source=DESKTOP-SJT1AB6\\SQLEXPRESS;Initial Catalog=loginpage;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        protected bool CheckUserExists(string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM loginpage WHERE Username = @username";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }

    class StoreApp : UserService
    {
        List<Product> products = new List<Product>();
        User currentUser = null;
        Cart cart = new Cart();

        public void Run()
        {
            LoadProducts();
            while (true)
            {
                Console.WriteLine("=== Welcome to the Store ===");
                Console.WriteLine("1. Register\n2. Login\n3. Exit");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();

                if (choice == "1") Register();
                else if (choice == "2") Login();
                else if (choice == "3") break;
                else Console.WriteLine("Invalid choice!\n");
            }
        }

        void LoadProducts()
        {
            products.Clear();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT ID, Name, Price FROM Products";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Product p = new Product();
                        p.ID = reader.GetInt32(0);
                        p.Name = reader.GetString(1);
                        p.Price = reader.GetDecimal(2);
                        products.Add(p);
                    }
                    Console.WriteLine(products.Count + " products loaded.\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        void Register()
        {
            Console.Write("Choose username: ");
            string username = Console.ReadLine();
            Console.Write("Choose password: ");
            string password = Console.ReadLine();

            if (CheckUserExists(username))
            {
                Console.WriteLine("Username already exists.\n");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO loginpage (Username, Password) VALUES (@u, @p)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                    cmd.ExecuteNonQuery();
                    Console.WriteLine("Registered successfully!\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        void Login()
        {
            Console.Write("Enter username: ");
            string username = Console.ReadLine();
            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM loginpage WHERE Username = @u AND Password = @p";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        Console.WriteLine("Login successful!\n");
                        currentUser = new User();
                        currentUser.Username = username;
                        currentUser.Password = password;
                        MainMenu();
                    }
                    else
                    {
                        Console.WriteLine("Invalid credentials.\n");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        void MainMenu()
        {
            cart.Clear();
            while (true)
            {
                Console.WriteLine("--- Main Menu ---");
                Console.WriteLine("1. View Products\n2. Add to Cart\n3. View Cart\n4. Place Order\n5. View Order History\n6. Logout");
                Console.Write("Option: ");
                string choice = Console.ReadLine();

                if (choice == "1") ShowProducts();
                else if (choice == "2") AddToCart();
                else if (choice == "3") cart.View();
                else if (choice == "4") PlaceOrder();
                else if (choice == "5") ViewOrderHistory();
                else if (choice == "6") break;
                else Console.WriteLine("Invalid option!\n");
            }
        }

        void ShowProducts()
        {
            Console.WriteLine("\nID\tName\tPrice");
            foreach (Product p in products)
            {
                p.DisplayInfo();
            }
        }

        void AddToCart()
        {
            Console.Write("Enter Product ID: ");
            int id = int.Parse(Console.ReadLine());
            Product selected = null;
            foreach (Product p in products)
            {
                if (p.ID == id)
                {
                    selected = p;
                    break;
                }
            }
            if (selected == null)
            {
                Console.WriteLine("Product not found.\n");
                return;
            }

            Console.Write("Enter Quantity: ");
            int qty = int.Parse(Console.ReadLine());
            cart.Add(selected, qty);
            Console.WriteLine(qty + " x " + selected.Name + " added.\n");
        }

        void PlaceOrder()
        {
            if (cart.Items.Count == 0)
            {
                Console.WriteLine("Cart is empty.\n");
                return;
            }

            Order order = new Order();
            order.Items = new List<CartItem>(cart.Items);
            order.OrderDate = DateTime.Now;
            decimal total = 0;
            foreach (CartItem item in cart.Items)
                total += item.Product.Price * item.Quantity;
            order.TotalAmount = total;

            Console.WriteLine("Order placed successfully!");
            Console.WriteLine("Date: " + order.OrderDate);
            Console.WriteLine("Total: $" + order.TotalAmount);
            currentUser.OrderHistory.Add(order);
            cart.Clear();
        }

        void ViewOrderHistory()
        {
            Console.WriteLine("\n--- Order History ---");
            if (currentUser.OrderHistory.Count == 0)
            {
                Console.WriteLine("No past orders.\n");
                return;
            }

            foreach (Order order in currentUser.OrderHistory)
            {
                Console.WriteLine("Date: " + order.OrderDate + ", Total: $" + order.TotalAmount);
                foreach (CartItem item in order.Items)
                {
                    Console.WriteLine(" - " + item.Product.Name + " x " + item.Quantity + " = $" + (item.Product.Price * item.Quantity));
                }
                Console.WriteLine();
            }
        }
    }

    class Program
    {
        static void Main()
        {
            StoreApp app = new StoreApp();
            app.Run();
        }
    }
}
