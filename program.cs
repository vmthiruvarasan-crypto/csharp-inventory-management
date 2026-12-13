using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace InventoryManagementSystem
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }

    public class InventoryManager
    {
        private List<Product> _products = new List<Product>();
        private readonly string _filePath = "inventory.json";

        public InventoryManager()
        {
            LoadData();
        }

        public void AddProduct(string name, string category, decimal price, int stock)
        {
            int nextId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(new Product
            {
                Id = nextId,
                Name = name,
                Category = category,
                Price = price,
                StockQuantity = stock
            });
            SaveData();
            Console.WriteLine("Product added successfully.");
        }

        public void ViewAllProducts()
        {
            if (!_products.Any())
            {
                Console.WriteLine("No products found in inventory.");
                return;
            }

            Console.WriteLine("\n--- Inventory List ---");
            foreach (var p in _products.OrderBy(p => p.Id))
            {
                Console.WriteLine($"ID: {p.Id} | Name: {p.Name} | Category: {p.Category} | Price: ${p.Price:F2} | Stock: {p.StockQuantity}");
            }
        }

        public void UpdateStock(int id, int newStock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            product.StockQuantity = newStock;
            SaveData();
            Console.WriteLine("Stock updated successfully.");
        }

        public void ShowLowStock(int threshold = 5)
        {
            var lowStockItems = _products.Where(p => p.StockQuantity <= threshold).ToList();
            Console.WriteLine($"\n--- Low Stock Alerts (<= {threshold}) ---");
            if (!lowStockItems.Any())
            {
                Console.WriteLine("All products have sufficient stock.");
                return;
            }

            foreach (var p in lowStockItems)
            {
                Console.WriteLine($"ID: {p.Id} | {p.Name} - Only {p.StockQuantity} left!");
            }
        }

        public void ShowTotalValuation()
        {
            decimal totalValue = _products.Sum(p => p.Price * p.StockQuantity);
            Console.WriteLine($"\nTotal Inventory Valuation: ${totalValue:F2}");
        }

        private void SaveData()
        {
            try
            {
                string json = JsonSerializer.Serialize(_products, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving data: {ex.Message}");
            }
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string json = File.ReadAllText(_filePath);
                    _products = JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            InventoryManager manager = new InventoryManager();

            while (true)
            {
                Console.WriteLine("\n1. Add Product\n2. View All\n3. Update Stock\n4. Low Stock Alerts\n5. Total Valuation\n6. Exit");
                Console.Write("Select an option: ");
                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Name: ");
                            string name = Console.ReadLine() ?? "";
                            Console.Write("Category: ");
                            string category = Console.ReadLine() ?? "";
                            Console.Write("Price: ");
                            decimal price = decimal.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Stock Quantity: ");
                            int stock = int.Parse(Console.ReadLine() ?? "0");
                            manager.AddProduct(name, category, price, stock);
                            break;
                        case "2":
                            manager.ViewAllProducts();
                            break;
                        case "3":
                            Console.Write("Product ID: ");
                            int id = int.Parse(Console.ReadLine() ?? "0");
                            Console.Write("New Stock: ");
                            int newStock = int.Parse(Console.ReadLine() ?? "0");
                            manager.UpdateStock(id, newStock);
                            break;
                        case "4":
                            manager.ShowLowStock();
                            break;
                        case "5":
                            manager.ShowTotalValuation();
                            break;
                        case "6":
                            return;
                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid numeric input. Please enter valid numbers.");
                }
            }
        }
    }
}
