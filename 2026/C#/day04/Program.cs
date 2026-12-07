var filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"../../../../../inputs/04.txt"));
var lines = File.ReadAllLines(filePath);

// Part 1
int instructionCount = 0;

foreach (var barcode in lines)
{
    instructionCount += FindShortestInstructionLength(barcode);
}
Console.WriteLine(instructionCount);

// Part 2
string massiveBarcode = lines.Aggregate((s1, s2) => s1 + s2);
Console.WriteLine(FindShortestInstructionLength(massiveBarcode));


int FindShortestInstructionLength(string barcode) 
{
    // Attempt to build out instructions of different lengths, smallest first
    for (int instructionLength = 1; instructionLength <= barcode.Length; instructionLength++)
    {
        bool valid = true;

        // Assume an instruction that can be anything to start
        char[] instruction = new char[instructionLength];
        for (int i = 0; i < instructionLength; i++)
        {
            // Wildcard
            instruction[i] = '*';
        }

        // For each character in the barcode, update any wildcards in the instruction to match 
        for (int b = 0; b < barcode.Length; b++)
        {
            int instructionIndex = b % instructionLength;
            
            // Skip when the barcode isn't picky
            if (barcode[b] == '?')
            {
                // Skip
            }
            // The current instruction allows any character here, update to match the barcode
            else if (instruction[instructionIndex] == '*')
            {
                instruction[instructionIndex] = barcode[b];
            }
            // The current instruction requires a specific letter, ensure the barcode matches
            else if (instruction[instructionIndex] != barcode[b])
            {
                valid = false;
                break;
            }
        }

        if (!valid) continue;

        return instructionLength;
    }

    throw new Exception("Could not build valid instruction somehow?");
}