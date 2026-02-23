using System.Text.RegularExpressions;
using static System.Reflection.Metadata.BlobBuilder;

var products = new[]
{
    new { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1000 },
    new { Id = 2, Name = "Phone", Category = "Electronics", Price = 500 },
    new { Id = 3, Name = "Shoes", Category = "Fashion", Price = 100 }
};
var names = products.Select(p => p.Name);

foreach (var n in names)
    Console.WriteLine(n);
Laptop
Phone
Shoes
3. SelectMany
var customers = new[]
{
    new { Name = "Alice", Orders = new[] { "Laptop", "Phone" } },
    new { Name = "Bob", Orders = new[] { "Shoes" } }
};

var allOrders = customers.SelectMany(c => c.Orders);

foreach (var o in allOrders)
    Console.WriteLine(o);
Laptop
Phone
Shoes
Products & Orders
var products = new[]
{
    new { Id = 1, Name = "Laptop" },
    new { Id = 2, Name = "Phone" },
    new { Id = 3, Name = "Shoes" }
};

var orders = new[]
{
    new { OrderId = 101, ProductId = 1, Quantity = 2 },
    new { OrderId = 102, ProductId = 1, Quantity = 1 },
    new { OrderId = 103, ProductId = 2, Quantity = 3 }
};
var groupJoin = from p in products
                join o in orders on p.Id equals o.ProductId into gj
                select new { Product = p.Name, Orders = gj };

foreach (var g in groupJoin)
{
    Console.WriteLine($"Product: {g.Product}");
    foreach (var o in g.Orders)
        Console.WriteLine($"   Order {o.OrderId}, Qty: {o.Quantity}");
}
Product: Laptop
Order 101, Qty: 2
   Order 102, Qty: 1
Product: Phone
   Order 103, Qty: 3
Product: Shoes
Grouping(GroupBy)
    var grouped = products.GroupBy(p => p.Category);
foreach (var g in grouped)
{
    Console.WriteLine($"Category: {g.Key}");
    foreach (var p in g) Console.WriteLine($"  {p.Name}");
}
Category: Electronics
Laptop
  Phone
Category: Fashion
  Shoes
  T - Shirt
Category: Books
  Book
Aggregation(Count, Sum, Average, Min, Max)
Console.WriteLine($"Total Products: {products.Count()}");
Console.WriteLine($"Total Price Sum: {products.Sum(p => p.Price)}");
Console.WriteLine($"Average Price: {products.Average(p => p.Price)}");
Console.WriteLine($"Cheapest Product: {products.Min(p => p.Price)}");
Console.WriteLine($"Most Expensive Product: {products.Max(p => p.Price)}");
Total Products: 5
Total Price Sum: 1670
Average Price: 334
Cheapest Product: 20
Most Expensive Product: 1000
