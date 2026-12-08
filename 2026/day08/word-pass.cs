static string ComputePassword(string seed, int start, int length)
{
    string password = seed;
    int step = 1;
    while (password.Length < start + length)
    {
        password += string.Join("", password.Substring(step - 1, step).Reverse());
        step += 1;
    }
    return password.Substring(start - 1, length);
}

string[] input = File.ReadAllLines("input").Select(line => line.Split(": ")[1]).ToArray();

string seed = input[0];
int start = int.Parse(input[1]);
int length = int.Parse(input[2]);

Console.WriteLine(ComputePassword(seed, start, length));
