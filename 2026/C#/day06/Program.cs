var filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"../../../input.txt"));
var lines = File.ReadAllLines(filePath);

HashSet<(int, int)> connections = [];
Dictionary<int, HashSet<int>> connectionLookup = [];

foreach (var line in lines)
{
    var parts = line.Split("-");
    var key = int.Parse(parts[0]);
    var values = parts[1].Split(",");
    
    if (!connectionLookup.ContainsKey(key)) connectionLookup.Add(key, []);
    foreach (var val in values)
    {
        var v = int.Parse(val);
        connections.Add((key, v));
        connections.Add((v, key));
        
        connectionLookup[key].Add(v);
        if (!connectionLookup.ContainsKey(v)) connectionLookup.Add(v, []);
        connectionLookup[v].Add(key);
    }
}

// Part 1
// Find the 4 corners
Queue<int> toVisit = [];
HashSet<int> visited = [];
foreach (var kvp in connectionLookup)
{
    // Corners have only 2 connections
    if (kvp.Value.Count == 2)
    {
        toVisit.Enqueue(kvp.Key);
        visited.Add(kvp.Key);
    }
}

// Depth first flood-fill from the corners will find the center id last
int lastVisited = -1;
while (toVisit.Count > 0)
{
    int id = toVisit.Dequeue();
    lastVisited = id;
    foreach (var connection in connectionLookup[id])
    {
        if (!visited.Contains(connection))
        {
            toVisit.Enqueue(connection);
            visited.Add(connection);
        }
    }
}
Console.WriteLine(lastVisited);


// Part 2
var corner = connectionLookup.First(x => x.Value.Count == 2);
var map = BuildMap(corner.Key, connectionLookup);

List<(int x, int y)> knownPoints = [(47, 30), (29, 59), (56, 35)];

// Translate map to move point 1 to correct location
var point1 = map.GetPoint(1);
map.Translate(knownPoints[0].x - point1.x, knownPoints[0].y - point1.y);

// Try all reflections/rotations until we land in the right spot
for (int i = 0; i < 8; i++)
{
    if (map.GetPoint(2) == knownPoints[1] && map.GetPoint(3) == knownPoints[2])
    {
        var p = map.GetPoint(2026);
        Console.WriteLine($"{p.x},{p.y}");
        return;
    }

    map.Rotate(knownPoints[0]);
    if (i == 3)
    {
        map.ReflectX(knownPoints[0].x);
    }
}


Map BuildMap(int startingId, Dictionary<int, HashSet<int>> connectionLookup)
{
    Map map = new();
    
    // Add all the edge pieces
    AddCornersAndEdges(map, connectionLookup, startingId, (0, 0), (0, 1));
    
    // Determine side length
    var corners = connectionLookup.Where(x => x.Value.Count == 2).Select(x => x.Key).Take(2).ToList();
    var a = map.GetPoint(corners[0]);
    var b = map.GetPoint(corners[1]);
    int sideLength = Math.Max(Math.Abs(a.x - b.x), Math.Abs(a.y - b.y)) + 1;

    // Infer the rest
    for (int y = 1; y < sideLength -1; y++) 
    {
        for (int x = 1; x < sideLength - 1; x++)
        {
            // Get the only possible ID given the known neighbors
            var left = map.GetID((x - 1, y));
            var down = map.GetID((x, y - 1));
            int id = connectionLookup[left].Intersect(connectionLookup[down]).FirstOrDefault(c => !map.HasID(c));
            if (id == 0)
            {
                continue;
            }
            map.AddID((x, y), id);
        }
    }
    return map;
}

void AddCornersAndEdges(Map map, Dictionary<int, HashSet<int>> connectionLookup, int cornerID, (int x, int y) position, (int dx, int dy) tangent)
{
    map.AddID(position, cornerID);
    // Arbitrarily pick one of the corner connections
    int edge = connectionLookup[cornerID].First(c => !map.HasID(c));
    while (true)
    {
        position.x += tangent.dx;
        position.y += tangent.dy;
        map.AddID(position, edge);

        int nextEdge = connectionLookup[edge].FirstOrDefault(c => connectionLookup[c].Count == 3 && !map.HasID(c));
        if (nextEdge == 0)
        {
            int nextCorner = connectionLookup[edge].FirstOrDefault(c => connectionLookup[c].Count == 2 && !map.HasID(c));
            if (nextCorner == 0)
            {
                return;
            }
            position.x += tangent.dx;
            position.y += tangent.dy;
            AddCornersAndEdges(map, connectionLookup, nextCorner, position, (tangent.dy, -tangent.dx));
            return;
        }
        else
        {
            edge = nextEdge;
        }
    }
}


class Map
{
    Dictionary<(int x, int y), int> grid = [];
    Dictionary<int, (int x, int y)> lookup = [];
    
    public bool HasPoint((int x, int y) point) => grid.ContainsKey(point);
    
    public bool HasID(int id) => lookup.ContainsKey(id);
    public void AddID((int x, int y) point, int id)
    {
        grid.Add(point, id);
        lookup.Add(id, point);
    }
    public (int x, int y) GetPoint(int id) => lookup[id];
    public int GetID((int x, int y) point) => grid[point];

    public void Translate(int dx, int dy)
    {
        Dictionary<(int x, int y), int> newGrid = [];
        Dictionary<int, (int x, int y)> newLookup = [];
        foreach (var kvp in lookup)
        {
            var newPos = (kvp.Value.x + dx, kvp.Value.y + dy);
            newGrid.Add(newPos, kvp.Key);
            newLookup.Add(kvp.Key, newPos);
        }

        grid = newGrid;
        lookup = newLookup;
    }

    public void Reflect(int sx, int sy, int cx, int cy)
    {
        Dictionary<(int x, int y), int> newGrid = [];
        Dictionary<int, (int x, int y)> newLookup = [];
        foreach (var kvp in lookup)
        {
            var newPos = ((kvp.Value.x - cx) * sx + cx, (kvp.Value.y - cy) * sy + cy);
            newGrid.Add(newPos, kvp.Key);
            newLookup.Add(kvp.Key, newPos);
        }

        grid = newGrid;
        lookup = newLookup;
    }

    public void ReflectX(int cx)
    {
        Dictionary<(int x, int y), int> newGrid = [];
        Dictionary<int, (int x, int y)> newLookup = [];
        foreach (var kvp in lookup)
        {
            var newPos = ((kvp.Value.x - cx) * -1 + cx, kvp.Value.y);
            newGrid.Add(newPos, kvp.Key);
            newLookup.Add(kvp.Key, newPos);
        }

        grid = newGrid;
        lookup = newLookup;
    }

    public void Rotate((int x, int y) center)
    {
        Dictionary<(int x, int y), int> newGrid = [];
        Dictionary<int, (int x, int y)> newLookup = [];
        foreach (var kvp in lookup)
        {
            (int x, int y) offset = (kvp.Value.x - center.x, kvp.Value.y - center.y);
            offset = (offset.y, -offset.x);
            var newPos = (center.x + offset.x, center.y + offset.y);
            newGrid.Add(newPos, kvp.Key);
            newLookup.Add(kvp.Key, newPos);
        }

        grid = newGrid;
        lookup = newLookup;
    }
}