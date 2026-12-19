using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_kt8_lxp_
{
    
        internal class Program
        {
            static void Main(string[] args)
            {
                var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200 },
                new Product { Id = 2, Name = "Mouse", Category = "Electronics", Price = 30 },
                new Product { Id = 3, Name = "Chair", Category = "Furniture", Price = 150 },
                new Product { Id = 4, Name = "Table", Category = "Furniture", Price = 300 },
                new Product { Id = 5, Name = "Keyboard", Category = "Electronics", Price = 80 },
                new Product { Id = 6, Name = "Monitor", Category = "Electronics", Price = 400 }
            };

                var orders = new List<Order>
            {
                new Order { Id = 1, CustomerName = "Alex", ProductId = 1, Quantity = 1 },
                new Order { Id = 2, CustomerName = "Maria", ProductId = 2, Quantity = 3 },
                new Order { Id = 3, CustomerName = "Alex", ProductId = 3, Quantity = 2 },
                new Order { Id = 4, CustomerName = "John", ProductId = 4, Quantity = 1 },
                new Order { Id = 5, CustomerName = "Maria", ProductId = 5, Quantity = 2 },
                new Order { Id = 6, CustomerName = "John", ProductId = 6, Quantity = 1 },
                new Order { Id = 7, CustomerName = "Alex", ProductId = 5, Quantity = 1 }
            };

                Console.WriteLine("1. Products more than 100:");
                var task1 = products.Where(p => p.Price > 100).OrderByDescending(p => p.Price);
                foreach (var p in task1)
                {
                    p.ShowInfo();
                }

                Console.WriteLine("\n2. Product names alphabetically:");
                var task2 = products.OrderBy(p => p.Name).Select(p => p.Name);
                foreach (var name in task2)
                {
                    Console.WriteLine(name);
                }

                Console.WriteLine("\n3. Unique customers:");
                var task3 = orders.Select(o => o.CustomerName).Distinct();
                foreach (var name in task3)
                {
                    Console.WriteLine(name);
                }

                Console.WriteLine("\n4. Categories and average price:");
                var task4 = products.GroupBy(p => p.Category);
                foreach (var group in task4)
                {
                    Console.WriteLine($"Category: {group.Key}, average price: {group.Average(p => p.Price)}");
                }

                Console.WriteLine("\n5. Orders with products:");
                var task5 = from o in orders
                            join p in products on o.ProductId equals p.Id
                            select new
                            {
                                o.CustomerName,
                                p.Name,
                                o.Quantity,
                                Total = p.Price * o.Quantity
                            };

                foreach (var item in task5)
                {
                    Console.WriteLine($"Customer: {item.CustomerName}, product: {item.Name}, quantity: {item.Quantity}, total: {item.Total}");
                }

                Console.ReadKey();
            }
        }

        class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public decimal Price { get; set; }

            public void ShowInfo()
            {
                Console.WriteLine($"ID: {Id}, name: {Name}, category: {Category}, price: {Price}");
            }
        }

        class Order
        {
            public int Id { get; set; }
            public string CustomerName { get; set; }
            public int ProductId { get; set; }
            public int Quantity { get; set; }
        }
}
