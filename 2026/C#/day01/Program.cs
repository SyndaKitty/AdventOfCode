var filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"../../../../../inputs/01.txt"));
var lines = File.ReadAllLines(filePath);

Dictionary<long, int> counts = new();

foreach (var line in lines)
{
    var id = long.Parse(line);
    if (!counts.ContainsKey(id))
    {
        counts.Add(id, 0);
    }
    counts[id]++;
}

var top3 = counts.OrderByDescending(kvp => kvp.Value).Take(3).Select(x => x.Key);
Console.WriteLine(top3.Aggregate((a, b) => a * b));

var bottom3 = counts.OrderBy(kvp => kvp.Value).Take(3).Select(x => x.Key);
Console.WriteLine(bottom3.Aggregate((a, b) => a * b));