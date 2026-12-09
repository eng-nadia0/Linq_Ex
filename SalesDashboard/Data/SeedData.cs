namespace SalesDashboard.Data;

using SalesDashboard.Models;



public static class SeedData
{
    public static (
        List<Customer> Customers,
        List<Category> Categories,
        List<Product> Products,
        List<Sale> Sales )
    Create()
    {
        var categories = new List<Category>
        {
            new(1, "Electronics"),
            new(2, "Groceries"),
            new(3, "Home & Kitchen"),
            new(4, "Books"),
        };

        var products = new List<Product>
        {
            new(1, "Laptop", 1, 25_000m),
            new(2, "Smartphone", 1, 15_000m),
            new(3, "Headphones", 1, 2_000m),
            new(4, "Coffee", 2, 250m),
            new(5, "Olive Oil", 2, 600m),
            new(6, "Desk Lamp", 3, 900m),
            new(7, "Notebook", 4, 80m),
            new(8, "Novel", 4, 350m),
            new(9, "Blender", 3, 1_800m),
            new(10, "Monitor", 1, 7_000m),
        };

        var customers = new List<Customer>
        {
            new(1, "Ahmed Ali", "ahmed.ali@example.com"),
            new(2, "Mona Hassan", "mona.hassan@example.com"),
            new(3, "Sara Ibrahim", "sara.ibrahim@example.com"),
            new(4, "Omar Khaled", "omar.khaled@example.com"),
            new(5, "Nour Adel", "nour.adel@example.com"),
            new(6, "Youssef Samir", "youssef.samir@example.com"),
            new(7, "Salma Tarek", "salma.tarek@example.com"),
            new(8, "Karim Mostafa", "karim.mostafa@example.com"),
        };

        // 23 sales. Sara (Id 3) and Salma (Id 7) have no sales,
        // so the customer report must still show them with 0 / 0.
        var sales = new List<Sale>
        {
            new(1, 1, 1, 1, new DateTime(2026, 1, 3)),
            new(2, 2, 4, 4, new DateTime(2026, 1, 5)),
            new(3, 4, 10, 1, new DateTime(2026, 1, 7)),
            new(4, 5, 4, 2, new DateTime(2026, 1, 9)),
            new(5, 6, 2, 1, new DateTime(2026, 1, 12)),
            new(6, 8, 1, 1, new DateTime(2026, 1, 15)),
            new(7, 1, 3, 3, new DateTime(2026, 1, 18)),
            new(8, 4, 6, 2, new DateTime(2026, 1, 20)),
            new(9, 5, 5, 1, new DateTime(2026, 1, 22)),
            new(10, 6, 3, 1, new DateTime(2026, 1, 25)),
            new(11, 8, 10, 2, new DateTime(2026, 1, 28)),
            new(12, 4, 7, 10, new DateTime(2026, 2, 1)),
            new(13, 5, 8, 1, new DateTime(2026, 2, 3)),
            new(14, 6, 4, 3, new DateTime(2026, 2, 6)),
            new(15, 8, 6, 1, new DateTime(2026, 2, 9)),
            new(16, 4, 8, 2, new DateTime(2026, 2, 12)),
            new(17, 6, 5, 2, new DateTime(2026, 2, 15)),
            new(18, 8, 9, 2, new DateTime(2026, 2, 18)),
            new(19, 4, 9, 1, new DateTime(2026, 2, 21)),
            new(20, 6, 7, 5, new DateTime(2026, 2, 24)),
            new(21, 8, 2, 1, new DateTime(2026, 2, 26)),
            new(22, 6, 8, 1, new DateTime(2026, 2, 28)),
            new(23, 8, 4, 1, new DateTime(2026, 3, 2)),
        };

        return (customers, categories, products, sales);
    }
}