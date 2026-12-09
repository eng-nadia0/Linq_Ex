
namespace SalesDashboard.Features;

using SalesDashboard.Data;
using SalesDashboard.Models;   
public static class Task2
{
    public static void Run()
    {
        var sales = SeedData.Create().Sales;
        var customers = SeedData.Create().Customers;
        var products = SeedData.Create().Products;


        // Filter sales above a specified amount.
        int amountThreshold = 5;
        var filteredSales = sales.Where(s => s.Quantity > amountThreshold);
        Print("Sales above specified amount", filteredSales);
        

        //Find customers who have at least one purchase.
        var customerSales=customers
        .Where(c => sales.Any(s => s.CustomerId == c.Id))
        .Select(c => new{ id=c.Id, name=c.Name});
        Print("Customer Sales More Than 1", customerSales);


        //Check whether all products have valid prices.
        var valid=products.All(c => c.Price>0);
       if(valid)
       {
        Console.WriteLine("All products have Valid Price");
       }
       else
       {
        Console.WriteLine("There are Invalid prices");
       }



        //Practice OfType using a heterogeneous collection.

        object[] heterogeneous = { 1, "Hello", 3.14, "World", 42, true };

        var nums= heterogeneous.OfType<int>();
        Print("Integers in Heterogeneous Collection", nums);
    }

    public static void AhmedSales()
    {
        
        var sales = SeedData.Create().Sales;
        var customers = SeedData.Create().Customers;


       //Find sales belonging to a specific customer.
       var prod=sales
       .Where(s=>customers.Any(c=>c.Name=="Ahmed Ali" && c.Id==s.CustomerId  ));
       Print("Sales of Ahmed Ali",prod);
    }
    
    static void Print<T>(string title, IEnumerable<T> data)
    {
        Console.WriteLine("\n");

        Console.WriteLine($"////////// {title} //////////");
        foreach (var item in data)
            Console.WriteLine(item);
    }
    }