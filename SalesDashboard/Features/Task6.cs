
namespace SalesDashboard.Features;

using SalesDashboard.Data;
using SalesDashboard.Models;
public static class Task6
{
    public static void Run()
    {
        var sales = SeedData.Create().Sales;
        var customers = SeedData.Create().Customers;
        var products = SeedData.Create().Products;
        var Categories = SeedData.Create().Categories;


        //Join sales with customers.
        var SalesCust = sales.Join(customers,
        s => s.CustomerId,
        c => c.Id,
        (s, c) => new { s, c }
        );
        Print("Join sales with customers", SalesCust);


        //Join sales with products.
        var SalesProd = sales.Join(products,
           s => s.ProductId,
           p => p.Id,
           (s, p) => new { s, p }
           );
        Print("Join sales with Product", SalesProd);




        
        //Use GroupJoin to retrieve each customer's sales.
        var CustmerSales = customers.GroupJoin(sales,
        c => c.Id,
        s => s.CustomerId,
        (c, s) => new
        {
            CustmerName = c.Name,
            Sales = s.ToList()
        }
        );
        Console.WriteLine($"//////////customers' sales //////////");
        foreach (var customer in CustmerSales)
        {
            Console.WriteLine($"Customer: {customer.CustmerName}");
            if (customer.Sales.Count() == 0)
            {
                Console.WriteLine($"Null");
                continue;
            }
            foreach (var sale in customer.Sales)
            {
                Console.WriteLine(
                    $"Sale ID: {sale.Id}, Quantity: {sale.Quantity}, Date: {sale.SaleDate}");
            }
        }


        //Implement a left outer join.
        var leftJoin = customers.GroupJoin(sales,
        c=>c.Id,
        s=>s.CustomerId,
        (Cu, Sa) =>new
        {
            Customer=Cu,
            Sales=Sa
        })
        .SelectMany(
            x=>x.Sales.DefaultIfEmpty(),
            (x, s)=>new{

            CustomerName = x.Customer.Name,
            Sale = s==null? (Object?)"NULL":s
            
        });
        Print("Left Join",leftJoin);





        //Find customers without sales.
        var NoSales = customers.GroupJoin(sales,
        c=>c.Id,
        s=>s.CustomerId,
        (Cu, Sa) =>new
        {
            Customer=Cu,
            Sales=Sa
        })
        .Where(s=>!s.Sales.Any());

        Print("customers without sales",NoSales);
    }

    public static void Report()
    {
        var sales = SeedData.Create().Sales;
        var products = SeedData.Create().Products;
        var customers = SeedData.Create().Customers;

        //Combine sales, customers, and products into a report.

        var Rpeort= sales.Join(products,
           s => s.ProductId,
           p => p.Id,
           (s, p) => new { Sale=s,Product=p }
           )
           .Join(customers,
           x=>x.Sale.CustomerId,
           c=>c.Id,
           (x, c) => new
           {
            CustomerID=c.Id , 
            CustomerName=c.Name , 
            ProductName=x.Product.Name , 
            Quantity=x.Sale.Quantity , 
            ProductsTotalPrice=x.Product.Price *x.Sale.Quantity, 
            Date=x.Sale.SaleDate
           }
           );
           Print("sales, customers, and products report",Rpeort);


    }


    static void Print<T>(string title, IEnumerable<T> data)
    {
        Console.WriteLine("\n");
        Console.WriteLine($"////////// {title} //////////");
        foreach (var item in data)
            Console.WriteLine(item);
    }
}