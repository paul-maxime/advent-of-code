
List<(int a, int b)> connections = File.ReadAllLines("input")
    .Select(line => line.Split("-"))
    .SelectMany(data => data[1].Split(",").Select(int.Parse).Select(number => (int.Parse(data[0]), number)).ToList())
    .ToList();

Dictionary<int, HashSet<int>> nodes = [];

foreach ((int a, int b) in connections)
{
    if (!nodes.ContainsKey(a)) nodes.Add(a, []);
    if (!nodes.ContainsKey(b)) nodes.Add(b, []);
    nodes[a].Add(b);
    nodes[b].Add(a);
}

List<int> corners = nodes.Where(x => x.Value.Count == 2).Select(x => x.Key).ToList();

int DistanceFromTo(int start, int end)
{
    Queue<(int node, int distance)> open = [];
    HashSet<int> closed = [ start ];
    open.Enqueue((start, 0));

    while (open.Count > 0)
    {
        (int current, int distance) = open.Dequeue();
        if (current == end) return distance;

        foreach (int next in nodes[current])
        {
            if (!closed.Add(next)) continue;
            open.Enqueue((next, distance + 1));
        }
    }

    throw new Exception("no path :(");
}

Console.WriteLine($"Corners: {string.Join(", ", corners)}");

Console.WriteLine("Center: " + nodes.Keys.First(node =>
    DistanceFromTo(node, corners[0]) == DistanceFromTo(node, corners[1]) &&
    DistanceFromTo(node, corners[0]) == DistanceFromTo(node, corners[2]) &&
    DistanceFromTo(node, corners[0]) == DistanceFromTo(node, corners[3])
));

Dictionary<int, (int dx, int dy)> cornerLocations = [];

foreach (int corner in corners)
{
    int distanceFrom1 = DistanceFromTo(corner, 1);
    int distanceFrom2 = DistanceFromTo(corner, 2);
    int distanceFrom3 = DistanceFromTo(corner, 3);

    bool checkA = distanceFrom1 < distanceFrom2;
    bool checkB = distanceFrom1 < distanceFrom3;
    bool checkC = distanceFrom2 < distanceFrom3;

    if (!checkA && !checkB && !checkC)
    {
        cornerLocations[corner] = (+1, +1);
    }
    if (checkA && !checkB && !checkC)
    {
        cornerLocations[corner] = (+1, -1);
    }
    if (checkA && checkB && checkC)
    {
        cornerLocations[corner] = (-1, -1);
    }
    if (!checkA && checkB && checkC)
    {
        cornerLocations[corner] = (-1, +1);
    }
}

if (cornerLocations.Count != 4)
{
    throw new Exception("my bad script is bad");
}

Dictionary<int, (int x, int y)> coordinates = [];

coordinates[1] = (47, 30);

void FillCoordinates(int node)
{
    foreach (int neighbor in nodes[node])
    {
        if (coordinates.ContainsKey(neighbor)) continue;

        var closerTo = corners.Where(corner => DistanceFromTo(neighbor, corner) < DistanceFromTo(node, corner)).ToList();

        int deltaX = cornerLocations[closerTo[0]].dx == cornerLocations[closerTo[1]].dx ? cornerLocations[closerTo[0]].dx : 0;
        int deltaY = cornerLocations[closerTo[0]].dy == cornerLocations[closerTo[1]].dy ? cornerLocations[closerTo[0]].dy : 0;

        coordinates[neighbor] = (coordinates[node].x + deltaX, coordinates[node].y + deltaY);

        FillCoordinates(neighbor);
    }
}

FillCoordinates(1);

Console.WriteLine(coordinates[2026]);
