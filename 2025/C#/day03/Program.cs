var filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\\..\\..\\..\\..\\inputs\\03.txt"));
var banks = File.ReadAllLines(filePath);

for (int part = 1; part <= 2; part++)
{
    long totalJoltage = 0;
    foreach (var bank in banks)
    {
        totalJoltage += GetMaxJoltage(bank, (part == 1 ? 2 : 12));
    }

    Console.WriteLine(totalJoltage);
}

long GetMaxJoltage(string bank, int selections) 
{
    var selectableBank = bank.Substring(0, bank.Length - selections + 1);
    
    (int firstDigitIndex, int largestDigit) = GetLargestDigit(selectableBank);
    
    if (selections == 1)
    {
        return largestDigit;
    }
    
    long otherSelections = GetMaxJoltage(bank.Substring(firstDigitIndex + 1), selections - 1);

    return long.Parse(largestDigit.ToString() + otherSelections.ToString());
}

(int index, int digit) GetLargestDigit(string text)
{
    int largestIndex = 0;
    for (int i = 1; i < text.Length; i++)
    {
        if (text[i] > text[largestIndex])
        {
            largestIndex = i;
        }
    }

    return (largestIndex, int.Parse(text[largestIndex].ToString()));
}