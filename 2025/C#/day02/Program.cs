var filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\\..\\..\\..\\..\\inputs\\02.txt"));
var input = File.ReadAllText(filePath);

for (int part = 1; part <= 2; part++)
{
    var ranges = input.Split(",");
    long totalInvalid = 0;
    foreach (var range in ranges)
    {
        var parts = range.Split("-");
        long low = long.Parse(parts[0]);
        long high = long.Parse(parts[1]);

        for (long i = low; i <= high; i++)
        {
            if (IsInvalid(i, part))
            {
                totalInvalid += i;
            }
        }
    }
    Console.WriteLine(totalInvalid);
}

bool IsInvalid(long value, int part)
{
    string text = value.ToString();

    if (part == 1)
    {
        if (text.Length % 2 != 0) return false;

        int partLength = text.Length / 2;
        return text.Substring(0, partLength) == text.Substring(partLength);
    }

    for (int segmentCount = 2; segmentCount <= text.Length; segmentCount++)
    {
        if (text.Length % segmentCount != 0) continue;
        int segmentLength = text.Length / segmentCount;

        string expectedSegment = text.Substring(0, segmentLength);
        bool valid = false;
        for (int i = 0; i < segmentCount; i++)
        {
            if (text.Substring(i * segmentLength, segmentLength) != expectedSegment)
            {
                valid = true;
                break;
            }
        }
        if (!valid)
        {
            return true;
        }
    }

    return false;
}