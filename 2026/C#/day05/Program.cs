using System.Numerics;
using Microsoft.VisualBasic;

var filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"../../../input.txt"));
var buttonsString = File.ReadAllText(filePath);

var buttons = buttonsString.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
// Some preprocessing to avoid some string manipulation later
buttons = buttons.Select(b => b.Replace("[", "").Replace("]", "")).ToList();

// Part 1
// Determine all unique button permutations
var buttonPermutations = Permutations(3, buttons);
var uniqueValues = new HashSet<int>();
foreach (var permutation in buttonPermutations)
{
    int value = 0;
    foreach (var button in permutation)
    {
        value = PressButton(value, button);
    }
    uniqueValues.Add(value);
}
Console.WriteLine(uniqueValues.Sum());

// Part 2
uniqueValues = [];
Queue<int> toVisit = new();

toVisit.Enqueue(0);

while (toVisit.Count > 0)
{
    int value = toVisit.Dequeue();
    foreach (var button in buttons)
    {
        int outValue = PressButton(value, button);
        if (outValue <= 9999 && !uniqueValues.Contains(outValue))
        {
            toVisit.Enqueue(outValue);
            uniqueValues.Add(outValue);
        }
    }
}
Console.WriteLine(uniqueValues.Sum());



List<List<string>> Permutations(int count, List<string> options)
{
    if (count == 0) return [];
    if (count == 1) return options.Select(o => (List<string>)[o]).ToList();
    
    List<List<string>> permutations = [];
    var subPermutations = Permutations(count - 1, options);
    foreach (var option in options)
    {
        foreach (var sub in subPermutations)
        {
            List<string> newPermutation = [.. sub, option];
            permutations.Add(newPermutation);
        }
    }
    return permutations;
}

int PressButton(int currentValue, string button)
{
    if (button.StartsWith("*"))
    {
        int op = int.Parse(button.Replace("*", ""));
        return currentValue * op;
    }
    else if (button.StartsWith("/"))
    {
        int op = int.Parse(button.Replace("/", ""));
        return currentValue / op;
    }
    else if (button.Contains("->"))
    {
        var ops = button.Split("->");
        return int.Parse(currentValue.ToString().Replace(ops[0], ops[1]));
    }
    else if (button.StartsWith("oct"))
    {
        currentValue = int.Parse(Conversion.Oct(currentValue));
    }
    else if (button.StartsWith("bksp"))
    {
        var s = currentValue.ToString();
        if (s.Length == 1)
        {
            return 0;
        }
        return int.Parse(s[..^1]);
    }
    else // Append
    {
        if (currentValue == 0) 
        {
            return int.Parse(button);
        }
        return int.Parse($"{currentValue}{button}");
    }
    return currentValue;
}
