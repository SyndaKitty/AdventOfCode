var filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\\..\\..\\..\\..\\inputs\\01.txt"));

var lines = File.ReadAllLines(filePath);

for (int part = 1; part <= 2; part++)
{
    int password = 0;
    int pointingAt = 50;
    foreach (var line in lines)
    {
        char direction = line[0];
        int amount = int.Parse(line[1..]) * (direction == 'L' ? -1 : 1);
        
        if (part == 1)
        {
            pointingAt += amount;
            pointingAt = Mod(pointingAt, 100);
            if (pointingAt == 0)
            {
                password++;
            }
        }


        if (part == 2)
        {
            for (int i = 0; i < Math.Abs(amount); i++)
            {
                pointingAt += Math.Sign(amount);
                pointingAt = Mod(pointingAt, 100);
                if (pointingAt == 0)
                {
                    password++;
                }
            }
        }
    }
    Console.WriteLine(password);
}

static int Mod(int v, int d)
{
    return (v % d + d) % d;
}