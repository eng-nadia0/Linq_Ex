
namespace SalesDashboard.Features;

using SalesDashboard.Data;
using SalesDashboard.Models;
public static class Task5
{
    public static void Run()
    {
        var sales = SeedData.Create().Sales;
        var customers = SeedData.Create().Customers;
        var products = SeedData.Create().Products;
        var Categories = SeedData.Create().Categories;


        //Group sales by product category.
        var GroupByProduct = sales
        .GroupBy(s => s.ProductId)
        .Select(s => new
        {
            ProductId = s.Key,
            ProductName = products.Where(p => s.Key == p.Id).Select(p => p.Name).FirstOrDefault(),
            SalesQuantity = s.Sum(m => m.Quantity)
        });
        Print("Group sales by product category", GroupByProduct);



        //        //Group sales by customer and year.

        var GroupBycustomer = sales
        .GroupBy(s => new
        {
            s.CustomerId,
            Year = s.SaleDate.Year
        });

        Console.WriteLine($"//////////Group sales by customer and year //////////");
        foreach (var Sales in GroupBycustomer)
        {
            Console.WriteLine(Sales.Key);
            foreach (var sale in Sales)
            {
                Console.WriteLine(sale);
            }
        }




        //Calculate the number of sales per customer.

        var NumOfSalesPerCust = sales
        .GroupBy(s => s.CustomerId)
        .Select(g => new
        {
            CustmerId = g.Key,
            CustmerName = customers.Where(s => g.Key == s.Id).Select(s => s.Name).FirstOrDefault(),
            NumOfSales = g.Count()
        });
        Print("number of sales per customer", NumOfSalesPerCust);



        // //Compare GroupBy and ToLookup.

        // 1-GroupBy
        // make Grouping By Key or Composit key
        // Deferred Execution
        // Type=>IEnumerabl
        // less time than Lookup

        // 2-LookUp
        // make Grouping By Key
        // immediate Execution
        // Type=>LookUp
        // Can Search By Key  =>Lookup(Key)

    }

    public static void RevenuePerCat()
    {
        var products = SeedData.Create().Products;
        var Categories = SeedData.Create().Categories;


        // Calculate revenue per category.
        var revenue = products
        .GroupBy(p => p.CategoryId)
        .Select(g => new
        {
            CategoryId = g.Key,
            CategoryName = Categories.Where(s => g.Key == s.Id).Select(s => s.Name).FirstOrDefault(),
            revenue = g.Sum(s => s.Price)
        });
        Print("revenue per category", revenue);


    }


    static void Print<T>(string title, IEnumerable<T> data)
    {
        Console.WriteLine("\n");
        Console.WriteLine($"////////// {title} //////////");
        foreach (var item in data)
            Console.WriteLine(item);
    }
}