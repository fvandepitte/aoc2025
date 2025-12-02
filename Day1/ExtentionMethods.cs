using System;

namespace Day1;

public static class ExtentionMethods
{
    public static IEnumerable<R> AggregateSequence<A, R>(this IEnumerable<A> items, R initial, Func<A, R, R> aggregator)
    {
        // Error cases go here.
        R result = initial;
        foreach (A item in items)
        {
            result = aggregator(item, result);
            yield return result;
        }
    }
}
