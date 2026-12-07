static long PushButton(string button, long value)
{
    if (button == "oct")
    {
        return long.Parse(Convert.ToString(value, 8));
    }
    if (button == "bksp")
    {
        return value / 10;
    }
    if (button[0] == '*')
    {
        return value * long.Parse(button[1..]);
    }
    if (button[0] == '/')
    {
        return value / long.Parse(button[1..]);
    }
    if (button.Contains("->"))
    {
        return long.Parse(value.ToString().Replace(button[0], button[3]));
    }
    return long.Parse(value + button);
}

static void ComputeSomeCookTimes(string[] buttons, long current, int remainingPresses, HashSet<long> values)
{
    if (remainingPresses < 0 && (values.Contains(current) || current >= 10000))
    {
        return;
    }
    values.Add(current);

    if (remainingPresses == 0)
    {
        return;
    }
    foreach (string button in buttons)
    {
        ComputeSomeCookTimes(buttons, PushButton(button, current), remainingPresses - 1, values);
    }
}

string[] buttons = File.ReadAllText("input").Trim()
    .Replace("[", "").Replace("]", "")
    .Split(" ");

HashSet<long> values = [];
ComputeSomeCookTimes(buttons, 0, 3, values);
Console.WriteLine(values.Sum());

values.Clear();
ComputeSomeCookTimes(buttons, 0, -1, values);
Console.WriteLine(values.Sum());
