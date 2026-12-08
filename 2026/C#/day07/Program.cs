var filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"../../../input.txt"));
var lines = File.ReadAllLines(filePath);

List<Instruction> instructions = [];

foreach (var line in lines)
{
    if (line.Contains("is at"))
    {
        var parts = line.Split([" is at ", ","], StringSplitOptions.RemoveEmptyEntries);
        var name = parts[0];
        var location = (int.Parse(parts[1]), int.Parse(parts[2]));
        instructions.Add(new At{Name = name, Location = location, Raw = line});
    }
    else if (line.Contains("is between"))
    {
        var parts = line.Split([" is between ", " and "], StringSplitOptions.RemoveEmptyEntries);
        var name = parts[0];
        var dep1 = parts[1];
        var dep2 = parts[2];
        instructions.Add(new Between{Name = name, Dep1 = dep1, Dep2 = dep2, Raw = line});
    }
    else
    {
        var parts = line.Split([" is ", ",", "+", " from "], StringSplitOptions.RemoveEmptyEntries);
        var name = parts[0];
        var offset = (int.Parse(parts[1]), int.Parse(parts[2]));
        var dep = parts[3];
        instructions.Add(new From{Name = name, Dep = dep, Offset = offset, Raw = line});
    }
}

var shovelInstruction = instructions.First(x => x.Name == "SHOVEL");
// var xInstructions = instructions.Where(x => x.Name == "X" || x.GetDependencies().Contains("X"));
List<Instruction> relevantInstructions = [..instructions];
Dictionary<string, (int x, int y)> locationLookup = [];

while (relevantInstructions.Count > 0 && !locationLookup.ContainsKey("SHOVEL"))
{
    for (int i = 0; i < relevantInstructions.Count; i++)
    {
        var instruction = relevantInstructions[i];
        // See if we can solve the instructions
        instruction.Evaluate(locationLookup);
    }
}


var shovelCoords = locationLookup["SHOVEL"];
Console.WriteLine(shovelCoords.x + "," + shovelCoords.y);
// var xCoords = locationLookup["X"];
// Console.WriteLine(xCoords.x + "," + xCoords.y);


abstract class Instruction
{
    public string Name = "";
    public string Raw = "";
    public virtual List<string> GetDependencies() { return []; }
    public abstract bool Evaluate(Dictionary<string, (int x, int y)> lookup);
}

class At : Instruction
{
    public (int x, int y) Location;

    public override bool Evaluate(Dictionary<string, (int x, int y)> lookup)
    {
        if (!lookup.ContainsKey(Name))
        {
            lookup.Add(Name, Location);
            Console.WriteLine($"Solved {Raw}");
        }
        return true;
    }
}

class Between : Instruction
{
    public string Dep1 = "";
    public string Dep2 = "";
    public override List<string> GetDependencies() { return [Dep1, Dep2]; }
    public override bool Evaluate(Dictionary<string, (int x, int y)> lookup)
    {
        // We need any 2 of 3 points to gain information from this instruction
        int knownPoints = 
            (lookup.ContainsKey(Dep1) ? 1 : 0) + 
            (lookup.ContainsKey(Dep2) ? 1 : 0) +
            (lookup.ContainsKey(Name) ? 1 : 0);
        if (knownPoints < 2)
        {
            // Console.WriteLine($"Cannot solve {Raw}");
            return false;
        }

        if (knownPoints == 3)
        {
            return true;
        }

        // Center is unknown
        if (!lookup.ContainsKey(Name))
        {
            var a = lookup[Dep1];
            var b = lookup[Dep2];
            lookup.Add(Name, ((a.x + b.x) / 2, (a.y + b.y) / 2));
            Console.WriteLine($"Solved {Raw}");
        }
        // An edge is unknown
        else
        {
            var center = lookup[Name];
            var edge = lookup.ContainsKey(Dep1) ? lookup[Dep1] : lookup[Dep2];
            var otherEdge = (2 * center.x - edge.x, 2 * center.y - edge.y);
            var otherEdgeKey = lookup.ContainsKey(Dep1) ? Dep2 : Dep1;
            lookup.Add(otherEdgeKey, otherEdge);
            Console.WriteLine($"Solved {Raw}");
        }
        return true;
    }
}

class From : Instruction
{
    public (int x, int y) Offset;
    public string Dep = "";
    public override List<string> GetDependencies() { return [Dep]; }
    public override bool Evaluate(Dictionary<string, (int x, int y)> lookup)
    {
        if (lookup.ContainsKey(Name))
        {
            if (!lookup.ContainsKey(Dep))
            {
                var c = lookup[Name];
                lookup.Add(Dep, (c.x - Offset.x, c.y - Offset.y));
                Console.WriteLine($"Solved {Raw}");
            }
            return true;
        }
        else if (lookup.ContainsKey(Dep))
        {
            if (!lookup.ContainsKey(Name))
            {
                var d = lookup[Dep];
                lookup.Add(Name, (d.x + Offset.x, d.y + Offset.y));
                Console.WriteLine($"Solved {Raw}");
            }
            return true;
        }
        // Console.WriteLine($"Cannot solve {Raw}");
        return false;
    }
}