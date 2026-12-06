var filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"../../../../../inputs/02.txt"));
var program = File.ReadAllText(filePath);

int distance = 0;
var waypoints = Waypoints();

// Part 1
foreach (var target in program)
{
    waypoints = waypoints.Skip(1);
    distance++;
    while (waypoints.First() != target)
    {
        waypoints = waypoints.Skip(1);
        distance++;
    }
}
Console.WriteLine(distance);

// Part 2
// Reorder program by roygbv
program = new string(program.OrderBy(x => "roygbv".IndexOf(x)).ToArray());

distance = 0;
var location = 'r';
foreach (var instruction in program)
{
    if (location == instruction)
    {
        distance += 6;
    }
    else
    {
        var current = "roygbv".IndexOf(location);
        var next = "roygbv".IndexOf(instruction);
        distance += 6 - (next - current);
        location = instruction;
    }
}
Console.WriteLine(distance);

IEnumerable<char> Waypoints() 
{
    while (true) {
        yield return 'r';
        yield return 'o';
        yield return 'y';
        yield return 'g';
        yield return 'b';
        yield return 'v';
    }
}