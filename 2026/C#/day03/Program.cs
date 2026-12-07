var filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"../../../../../inputs/03.txt"));
var lines = File.ReadAllLines(filePath);

// Map the forest
Dictionary<(int x, int y), bool> forest = new();
for (int y = 0; y < lines.Length; y++)
{
    var line = lines[y];
    for (int x = 0; x < line.Length; x++)
    {
        forest.Add((x, y), line[x] == '#');
    }
}

// Part 1
int maxSquareSize = Math.Max(lines.Length, lines.First().Length);
int squareCount = 0;
for (int y = 0; y < lines.Length - 1; y++)
{
    for (int x = 0; x < lines[y].Length - 1; x++)
    {
        int widthLeft = lines[y].Length - x;
        int heightLeft = lines.Length - y;
        int maxSize = Math.Min(maxSquareSize, Math.Min(widthLeft, heightLeft));
        
        for (int squareSize = 1; squareSize < maxSize; squareSize++)
        {
            if (
                forest[(x, y)] && 
                forest[(x + squareSize, y)] && 
                forest[(x + squareSize, y+ squareSize)] && 
                forest[(x, y+ squareSize)]
            ) {
              squareCount++;  
            }
        }
    }
}

Console.WriteLine(squareCount);

// Part 2
squareCount = 0;
for (int y = 0; y < lines.Length - 1; y++)
{
    for (int x = 0; x < lines[y].Length - 1; x++)
    {
        if (!forest[(x, y)])
        {
            continue;
        }
        for (int squareSize = 1; squareSize < maxSquareSize; squareSize++)
        {
            var valid = true;
            for (int rotation = 0;; rotation++)
            {
                (int x, int y) offset = (squareSize, rotation);
                (int x, int y) position = (x, y);
                var found = true;
                for (int i = 0; i < 3; i++)
                {
                    position.x += offset.x;
                    position.y += offset.y;
                    if (!forest.ContainsKey(position))
                    {
                        valid = false;
                        break;
                    }
                    if (!forest[position])
                    {
                        found = false;
                        break;
                    }
                    offset = RotateOffset(offset);
                }
                if (!valid) break;
                if (found) squareCount++;
            }
        }
    }
}
Console.WriteLine(squareCount);

(int x, int y) RotateOffset((int x, int y) offset)
{
    return (-offset.y, offset.x);
}