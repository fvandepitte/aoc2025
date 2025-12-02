using Microsoft.VisualBasic;

var input = File.ReadAllText("input.txt");
var segments = input.Split(',');

var validIds = new List<long>();
foreach (var segment in segments)
{
    var bounds = segment.Split('-');
    long start = long.Parse(bounds[0]);
    long end = long.Parse(bounds[1]);

    Console.WriteLine($"Range from {start} to {end}:");
    foreach (var number in GenerateRange(start, end))
    {
        var numberOfDigits = NumberOfDigits(number);
        if((numberOfDigits & 1) == 0 && number % RepeatingMultiplier(numberOfDigits) == 0)
        {
            validIds.Add(number);
            Console.WriteLine($"  Valid ID: {number}");   
        }
    }
}

Console.WriteLine($"Part 1: {validIds.Sum()}");

IEnumerable<long> GenerateRange(long start, long end)
{
    for (long i = start; i <= end; i++)
    {
        yield return i;
    }
}

long RepeatingMultiplier(long numberOfDigits)
{
    if((numberOfDigits & 1) == 0)
    {
        return (long)Math.Pow(10, numberOfDigits / 2) + 1;
    }

    return 0;
}


long NumberOfDigits(long number)
{
    return (long)Math.Floor(Math.Log10(number)) + 1;
}