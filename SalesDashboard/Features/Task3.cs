
namespace SalesDashboard.Features;

using SalesDashboard.Data;
using SalesDashboard.Models;
public static class Task3
{
    public static void Run()
    {
        var sales = SeedData.Create().Sales;
        var customers = SeedData.Create().Customers;
        var products = SeedData.Create().Products;


        //Project sales into a custom summary record.

        var salesSummary=sales.Select(s => new
        {
            SaleId=s.Id,
            CustomerName=customers.Where(c=>c.Id==s.CustomerId).Select(c=>c.Name).FirstOrDefault(),
            ProductName=products.Where(p=>p.Id==s.ProductId).Select(p=>p.Name).FirstOrDefault(),
            s.Quantity,
            TotalPrice=products.Where(p=>p.Id==s.ProductId).Sum(p=>p.Price*s.Quantity)
        });
        Print("Sales Summary",salesSummary);


        //Use SelectMany to flatten nested collections.
        var customerProducts=customers.SelectMany(c=>sales.Where(s=>s.CustomerId==c.Id).Select(s=>new{c.Name,s.ProductId,s.Quantity}));
        Print("Customer Products",customerProducts);


        //Create a top-products report.
        var bestPro = sales
        .OrderByDescending(s => s.Quantity)
        .Take(5)
        .Select(s => new
        {
            ProductId = s.ProductId,
            ProductName = products.Where(p => p.Id == s.ProductId)
            .Select(p => p.Name)
            .FirstOrDefault(),
            Mount=s.Quantity
        });
        Print("Top Products", bestPro);

        

    }
    public static void SortingData()
    {


        var sales = SeedData.Create().Sales;

         //Sort sales by date and then by amount.
        var SortSales=sales
        .OrderBy(s=>s.SaleDate)
        .ThenBy(s=>s.Quantity);
        Console.WriteLine("Sales Sorted by Date Then by Amount");
        Print("Sorted Data",SortSales);

        
    }


    static void Print<T>(string title, IEnumerable<T> data)
    {
        Console.WriteLine("\n");
        Console.WriteLine($"////////// {title} //////////");
        foreach (var item in data)
            Console.WriteLine(item);
    }
}