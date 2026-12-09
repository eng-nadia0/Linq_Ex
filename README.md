#Sales Data Analytics Dashboard

A .NET console application that answers business questions about sales data using LINQ. All data lives in memory (no database), so the focus stays on querying, transforming, grouping, joining, and analyzing collections.

.Objectives

Express data-processing requirements with LINQ (method syntax).
Understand when queries execute (deferred vs. immediate) and what they cost.
Build a small analytics dashboard on top of customers, products, categories, and sales.



.Features

_Deferred execution demo	Query runs only when enumerated; reacts to collection changes	Where, ToList
_Sales of a customer	Filter sales by customer	Where, Join
_Sorted sales report	Sales sorted by date, then amount	OrderBy, ThenBy, Select
_Paginated sales	Page through sales reports	OrderBy, Skip, Take
_Revenue per category	Revenue grouped by product category	GroupBy, Sum, Join
_Joined report	Sales + customer + product in one report	Join, GroupJoin
_Highest / lowest sales	Best and worst sale	MaxBy, MinBy
_Custom LINQ extensions	Own Where/Select-like operators using yield return	extension methods


Technologies

C# / .NET 10 (console application, top-level statements)
LINQ to Objects
Records for the domain models



LINQ Operators Used

Filtering / quantifiers: Where, OfType, Any, All, Contains
Projection / ordering: Select, SelectMany, OrderBy, ThenBy, OrderByDescending
Element / conversion: First, FirstOrDefault, Single, SingleOrDefault, DefaultIfEmpty, ToList, ToArray, ToDictionary, ToHashSet, ToLookup
Paging: Skip, Take
Grouping: GroupBy
Joining: Join, GroupJoin (left outer join with DefaultIfEmpty)
Aggregation: Sum, Count, Average, Min, Max, MinBy, MaxBy, Aggregate
Set operations: Distinct, DistinctBy, Union, Intersect, Except, Concat


Project Structure
Sprint3/
├── Sprint3.sln
├── LinqExercises/          # daily practice exercises
└── SalesDashboard/
    ├── Program.cs          # dashboard entry point / menu
    ├── Models/             # Customer, Product, Category, Sale (records)
    ├── Data/               # SeedData (in-memory sample data)
    └── Features/           # one file per task / report


Requirements: .NET SDK 10 .


