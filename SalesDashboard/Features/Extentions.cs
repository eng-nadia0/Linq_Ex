

public static class Extentions
{
    //Create a custom Where-like extension method.
    public static IEnumerable<T> MyWhere<T>(this IEnumerable<T> Value, Func<T, bool> Predecate)
    {
       

        foreach (var item in Value)
        {
            if (Predecate(item))
               yield return item;
        }

    }

        //Implement custom filtering and transformation operators.
    public static IEnumerable<TResult> MySelect<T, TResult>(this IEnumerable<T> Value, Func<T, TResult> selector)
    {
        foreach (var Re in Value)
        {
            yield return selector(Re);
        }
    }


    public static IEnumerable<T> MyTake<T>(this IEnumerable<T> Value, int num)
    {
        int counter = 0;

        foreach (var item in Value)
        {
            if (counter >= num)
                yield break;

            yield return item;
            counter++;
        }
    }


    public static IEnumerable<T> MySkip<T>(this IEnumerable<T> Value, int num)
    {
        int counter = 0;

        foreach (var item in Value)
        {
            if (counter < num)
            {
                counter++;
                continue;
            }

            yield return item;

        }
    }
    public static bool MyAny<T>(this IEnumerable<T> Value, Func<T, bool> check)
    {
        foreach (var Re in Value)
        {
            if (check(Re))
                return true;

        }
        return false;
    }

    public static int MyCount<T>(this IEnumerable<T> Value, Func<T, bool> check)
    {
        int counter = 0;
        foreach (var Re in Value)
        {
            if (check(Re))
                counter++;

        }
        return counter;
    }


    public static T MyFirst<T>(this IEnumerable<T> Value, Func<T, bool> check)
    {

        foreach (var Re in Value)
        {
            if (check(Re))
                return Re;

        }

        throw new InvalidOperationException(
            "Sequence contains no matching element");
    }
}