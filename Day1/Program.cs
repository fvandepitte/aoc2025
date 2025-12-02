using Day1;
var rotations = File.ReadAllLines("input.txt");

int startingNumber = 50;

var parsedRotations = new Queue<Rotation>(rotations.Select(Rotation.Parse));
var part1 = 0;
var part2 = 0;
var resultingNumber = startingNumber;
while (parsedRotations.Count > 0)
{
    var rotation = parsedRotations.Dequeue();
    while (rotation.Amount > 0)
    {
        var rotationResult = rotation.Rotate(resultingNumber);
        rotation = rotationResult.rotation;
        resultingNumber = rotationResult.resultingNumber;
        if (resultingNumber == 0)
            part2++;
    }
    if (resultingNumber == 0)
        part1++;
}

Console.WriteLine(part1);
Console.WriteLine(part2);

record Rotation(int Direction, int Amount)
{
    public static Rotation Parse(string rotation)
    {
        char directionChar = rotation[0];
        int amount = int.Parse(rotation.Substring(1));
        int direction = directionChar == 'L' ? -1 : 1;
        return new Rotation(direction, amount);
    }

    public static int Normalize(int number)
    {
        while (number < 0)
        {
            number += 100;
        }
        return number % 100;
    }

    public (Rotation rotation, int resultingNumber) Rotate(int number) => (this  with { Amount = Amount -1 },  Normalize(number + Math.Sign(Direction)));
}
