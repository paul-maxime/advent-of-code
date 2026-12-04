static bool CanPrint(string barcode, int length)
{
    char[] instructions = Enumerable.Repeat('?', length).ToArray();

    for (int index = 0; index < barcode.Length; index += length)
    {
        for (int i = 0; i < instructions.Length && index + i < barcode.Length; i++)
        {
            if (instructions[i] != '?' && barcode[index + i] != '?' && instructions[i] != barcode[index + i])
            {
                return false;
            }
            if (barcode[index + i] != '?')
            {
                instructions[i] = barcode[index + i];
            }
        }
    }
    return true;
}

static int ComputeCheapestInstructions(string barcode)
{
    return Enumerable.Range(1, barcode.Length).First(len => CanPrint(barcode, len));
}

string[] input = File.ReadAllLines("input");

Console.WriteLine(input.Sum(ComputeCheapestInstructions));
Console.WriteLine(ComputeCheapestInstructions(string.Join("", input)));
