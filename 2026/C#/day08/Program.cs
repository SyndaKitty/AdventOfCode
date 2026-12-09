var filePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"../../../input.txt"));
var lines = File.ReadAllLines(filePath);

var seed = lines[0].Split(": ")[1];
var passwordStart = int.Parse(lines[1].Split(": ")[1]);
var passwordLength= int.Parse(lines[2].Split(": ")[1]);
int minLengthRequired = passwordStart + passwordLength;

string passPasswordWord = seed;
for (int i = 0; passPasswordWord.Length < minLengthRequired; i++)
{
    var append = passPasswordWord.Substring(i, i + 1).ToCharArray();
    Array.Reverse(append);
    passPasswordWord = passPasswordWord + new string(append);
}

Console.WriteLine(passPasswordWord.Substring(passwordStart - 1, passwordLength));