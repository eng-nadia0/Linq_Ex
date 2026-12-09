
namespace SalesDashboard.Features;

using SalesDashboard.Data;
using SalesDashboard.Models;   
public static class Task1
{
    public static void Run()
    {
        var customers = SeedData.Create().Customers;
        var sales = SeedData.Create().Sales;
        

        //Compare deferred execution with ToList.
        var immediate = customers.Where(c => c.Id > 5).ToList();
        customers.Add(new Customer(10, "Hassan Ahmed", "hassan@example.com"));
        Print("Customers with Id > 5 Immediate", immediate);



        //Demonstrate multiple enumeration.
        int[] numbers = { 1, 2, 3, 4, 5 };
        int counter = 0;
        var query = numbers.Where(s =>
        {
            counter++;
            return s > 2;
        });
        Console.WriteLine($"Counter before enumeration: {counter}");
        foreach (var num in query){}
        Console.WriteLine($"Counter after enumeration: {counter}");
        var result = query.Any();
        Console.WriteLine($"Counter after Any(): {counter}");
        var Count = query.Count();
        Console.WriteLine($"Counter after Count(): {counter}");




        //Demonstrate captured variables in a LINQ query.
        int id=3;
        var CapturedQuery = customers.Where(c => c.Id > id);
        id = 4;
        Print("Captured Variables in LINQ Query", CapturedQuery);


        

    }

    public static void deferrd()
    {

        var customers = SeedData.Create().Customers;
        var sales = SeedData.Create().Sales;

        //Create a query using Where without executing it immediately.
        var deffered = customers.Where(c => c.Id > 5);
         //Modify the underlying collection and observe the query result.
        customers.Add(new Customer(9, "Ali Mohamed", "ali@example.com"));
        Print("Customers with Id > 5", deffered);
        
    }

    static void Print<T>(string title, IEnumerable<T> data)
    {
        Console.WriteLine("\n");
        Console.WriteLine($"////////// {title} //////////");
        foreach (var item in data)
            Console.WriteLine(item);
    }
}