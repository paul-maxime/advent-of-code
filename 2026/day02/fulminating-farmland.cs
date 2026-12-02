const string WAYPOINTS = "roygbv";
const char START = 'r';

static int DistanceBetween(char from, char to)
{
    int distance = WAYPOINTS.IndexOf(to) - WAYPOINTS.IndexOf(from);
    if (distance <= 0) distance += WAYPOINTS.Length;
    return distance;
}

static long WalkDistance(string path)
{
    char current = START;
    long total = 0;
    foreach (char destination in path)
    {
        int distance = DistanceBetween(current, destination);
        total += distance;
        current = destination;
    }
    return total;
}

static long ComputeLongestDistance(string path)
{
    var remaining = WAYPOINTS.Where(path.Contains).ToList();

    char current = START;
    long total = path.Count(c => c == START) * WAYPOINTS.Length;
    remaining.Remove(START);

    while (remaining.Count > 0)
    {
        char next = remaining.OrderByDescending(to => DistanceBetween(current, to)).First();
        remaining.Remove(next);
        total += DistanceBetween(current, next);
        total += (path.Count(c => c == next) - 1) * WAYPOINTS.Length;
        current = next;
    }

    return total;
}

string input = File.ReadAllText("input").Trim();

Console.WriteLine(WalkDistance(input));
Console.WriteLine(ComputeLongestDistance(input));
