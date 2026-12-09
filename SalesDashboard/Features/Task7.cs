
namespace SalesDashboard.Features;

using SalesDashboard.Data;
using SalesDashboard.Models;
public static class Task7
{
    public static void Run()
    {
        var sales = SeedData.Create().Sales;
        var customers = SeedData.Create().Customers;
        var products = SeedData.Create().Products;
        var Categories = SeedData.Create().Categories;


        //Calculate total revenue and average order value
        var TotalRevenue = sales.Sum(s => products.First(p => p.Id == s.ProductId).Price * s.Quantity);

        var AverageOrderValue = sales.Average(s =>
            products.First(p => p.Id == s.ProductId).Price * s.Quantity);
        Console.WriteLine($"Total Revenue: {TotalRevenue}");
        Console.WriteLine($"Average Order Value: {AverageOrderValue}");

        //Find the highest and lowest sales.
        var HighestSale = sales.MaxBy(s => s.Quantity);
        var LowestSale = sales.MinBy(s => s.Quantity);
        Console.WriteLine($"highest sale: {HighestSale}");
        Console.WriteLine($"Lowest sale: {HighestSale}");


        //Use Aggregate to implement a custom calculation.
        var CustomCalc = sales.Aggregate(0m, (Total, s) => Total + s.Quantity);

        Console.WriteLine($"Total Sales(aggregation): {CustomCalc}");



        //Compare customer lists using set operators.

        var customers2024 = customers
        .Where(c => c.Id <= 5)
        .Select(c => c.Name);

        var customers2025 = customers
            .Where(c => c.Id >= 3)
            .Select(c => c.Name);

        var allCustomers = customers2024.Union(customers2025);
        var commonCustomers = customers2024.Intersect(customers2025);
        var onlyFirstList = customers2024.Except(customers2025);
        Print($"allCustomers(Union):",allCustomers);
        Print($"commonCustomers(Intersect):",commonCustomers);
        Print($"onlyFirstList(Except):",onlyFirstList);


        //Remove duplicate products using DistinctBy.
        var Removedup=sales.DistinctBy(p=>p.ProductId);
        Print($"Remove duplicate:",Removedup);

    }
    public static void MostAndLeast()
    {
        var products = SeedData.Create().Products;

        //Find the most and least expensive products.
        var MostExpensiveProduct = products.MaxBy(p => p.Price);
        var LeastExpensiveProduct = products.MinBy(p => p.Price);
        Console.WriteLine($"Most Expensive: {MostExpensiveProduct?.Name}, Price: {MostExpensiveProduct?.Price}");
        Console.WriteLine($"Least Expensive: {LeastExpensiveProduct?.Name}, Price: {LeastExpensiveProduct?.Price}");
        
    }

    static void Print<T>(string title, IEnumerable<T> data)
    {
        Console.WriteLine("\n");
        Console.WriteLine($"////////// {title} //////////");
        foreach (var item in data)
            Console.WriteLine(item);
    }
}