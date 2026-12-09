using SalesDashboard.Data;
using SalesDashboard.Features;

if (args.Contains("--tasks", StringComparer.OrdinalIgnoreCase))
{
    TasksMenu();
    return;
}

while (true)
{
    Console.Clear();
    Console.WriteLine("========================================");
    Console.WriteLine("         SALES_DASHBOARD");
    Console.WriteLine("========================================");
    Console.WriteLine();
    Console.WriteLine("  1. neferred execution");
    Console.WriteLine("  2. Ahmed Ali sales");
    Console.WriteLine("  3. Sort sales");
    Console.WriteLine("  4. Paginated sales");
    Console.WriteLine("  5. Revenue per category");
    Console.WriteLine("  6. Sales report");
    Console.WriteLine("  7. Most and least expensive products");
    Console.WriteLine("  8. Custom extensions");
    Console.WriteLine("  9. Tasks Menue");
    Console.WriteLine("  0. Exit");
    Console.WriteLine();
    Console.Write("Select an option: ");

    switch (Console.ReadLine()?.Trim())
    {

        case "1":
            Console.Clear();
            Task1.deferrd();
            Pause();
            break;
        case "2":
            Console.Clear();
            Task2.AhmedSales();
            Pause();
            break;
        case "3":
            Console.Clear();
            Task3.SortingData();
            Pause();
            break;
        case "4":
            Console.Clear();
            Task4.Pagenation(1, 10);
            Pause();
            break;
        case "5":
            Console.Clear();
            Task5.RevenuePerCat();
            Pause();
            break;
        case "6":
            Console.Clear();
            Task6.Report();
            Pause();
            break;
        case "7":
            Console.Clear();
            Task7.MostAndLeast();
            Pause();
            break;
        case "8":
            Console.Clear();
            Extention();
            Pause();
            break;
        case "9":
            Console.Clear();
            TasksMenu();
            Pause();
            break;
        case "0":
            return;
        default:
            Console.WriteLine();
            Console.WriteLine("Invalid option.");
            Pause();
            break;
    }
}


void Pause()
{
    Console.WriteLine();
    Console.WriteLine("Press Enter to return to the menu...");
    Console.ReadLine();
}

void Extention()
{
    int[] arr = { 1, 2, 3, 4, 5 };

    Console.WriteLine("//////Extentions//////");
    Console.WriteLine("Tring Mywhere & MySelect ");
    var result = arr.MyWhere(a => a > 2)
    .MySelect(x => x * 2);
    foreach (var item in result)
    {
        Console.WriteLine(item);
    }

    Console.WriteLine("Tring MySkip & MyTake");
    var Result2 = arr.MySkip(2)
    .MyTake(3);
    foreach (var item in Result2)
    {
        Console.WriteLine(item);
    }

    Console.WriteLine("Tring MyAny & MyCount & MyFirst ");
    var Result3 = arr.MyAny(a => a < 0);
    Console.WriteLine(Result3);
    var Result4 = arr.MyCount(a => a > 0);
    Console.WriteLine(Result4);
    var Result5 = arr.MyFirst(s => s > 3);
    Console.WriteLine(Result5);
}

void TasksMenu()
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("========================================");
        Console.WriteLine("              TASKS MENU");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("  1. Task1.Run()");
        Console.WriteLine("  2. Task2.Run()");
        Console.WriteLine("  3. Task3.Run()");
        Console.WriteLine("  4. Task4.Run()");
        Console.WriteLine("  5. Task5.Run()");
        Console.WriteLine("  6. Task6.Run()");
        Console.WriteLine("  7. Task7.Run()");
        Console.WriteLine("  0. Exit");
        Console.WriteLine();
        Console.Write("Select a task: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                Console.Clear();
                Task1.Run();
                Pause();
                break;
            case "2":
                Console.Clear();
                Task2.Run();
                Pause();
                break;
            case "3":
                Console.Clear();
                Task3.Run();
                Pause();
                break;
            case "4":
                Console.Clear();
                Task4.Run();
                Pause();
                break;
            case "5":
                Console.Clear();
                Task5.Run();
                Pause();
                break;
            case "6":
                Console.Clear();
                Task6.Run();
                Pause();
                break;
            case "7":
                Console.Clear();
                Task7.Run();
                Pause();
                break;
            case "0":
                return;
            default:
                Console.WriteLine();
                Console.WriteLine("Invalid option.");
                Pause();
                break;
        }
    }
}