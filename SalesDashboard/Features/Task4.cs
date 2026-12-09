
namespace SalesDashboard.Features;

using SalesDashboard.Data;
using SalesDashboard.Models;
public static class Task4
{
    public static void Run()
    {
        var sales = SeedData.Create().Sales;
        var customers = SeedData.Create().Customers;
        var products = SeedData.Create().Products;


       //Demonstrate the behavior of First and Single.
        int[] numbers = { 1, 2, 3, 4, 5, 6 };

            var first=numbers.First();
           Console.WriteLine(first);
            var Single=numbers.Single(n=>n==3);
           Console.WriteLine(Single);



          //Handle missing elements using Default operators.
             int[] numbers1={1,2,3,3,4,5,6};
              var first1=numbers1.FirstOrDefault();
              if(first1==0)
              Console.WriteLine("No Numbers Found");
              else
             Console.WriteLine(first);

           try{
            var Single1=numbers1.SingleOrDefault(n=>n==3);
           Console.WriteLine(Single1);

           }
           catch{
              Console.WriteLine("There are more than 1 Num{3} ");
              }



        //Convert sequences into List, Array, Dictionary, HashSet, and Lookup.

        var li = numbers.ToList();
        var arr = numbers.ToArray();
        int key = 0;
        var dic = numbers.ToDictionary(
            d => key++,
            d => d
        );

        var hash = numbers.ToHashSet();
        int lkey = 0;
        var lok = numbers.ToLookup(
            l => lkey++,
            l => l
        );

        Print("List", li);
        Print("Array", arr);

        Console.WriteLine("////////// Dictionary //////////");
        foreach (var item in dic)
        {
            Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
        }
        Print("HashSet", hash);

        Console.WriteLine("////////// Lookup //////////");
        foreach (var item in dic)
        {
            Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
        }




        //Test empty collections and duplicate keys.
        int[] number = { };

        var result = number.Where(n => n > 10);
        if (!number.Any())
        {
            Console.WriteLine("Collection is empty");
        }
        else
        {
            Console.WriteLine("Collection has elements");
        }


    }
    public static void Pagenation(int StatrPageNum,int pagesize){


        var sales = SeedData.Create().Sales;
        
        //Implement paginated sales results.
        while (true)
        {
            var pagedSales = sales
                .OrderBy(s => s.Id)
                .Skip((StatrPageNum - 1) * pagesize)
                .Take(pagesize)
                .ToList();

            if (!pagedSales.Any())
            {
                Console.WriteLine("No more sales!");
                break;
            }

            Console.WriteLine($"Page {StatrPageNum}");

            foreach (var sale in pagedSales)
            {
                Console.WriteLine(
                    $"Sale ID: {sale.Id}, Quantity: {sale.Quantity}"
                );
            }

            Console.WriteLine("Press Enter for next page...");

            Console.ReadLine();

            StatrPageNum++;
        }
    }

    static void Print<T>(string title, IEnumerable<T> data)
    {
        Console.WriteLine("\n");
        Console.WriteLine($"////////// {title} //////////");
        foreach (var item in data)
            Console.WriteLine(item);
    }
}