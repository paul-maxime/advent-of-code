static bool IsSquare(string[] map, int x, int y, int size, int rotation)
{
    return map[y][x + rotation] == '#'
        && map[y + rotation][x + size] == '#'
        && map[y + size][x + size - rotation] == '#'
        && map[y + size - rotation][x] == '#';
}

static IEnumerable<bool> FindSquares(string[] map, bool withRotations)
{
    int width = map[0].Length;
    int height = map.Length;

    for (int x = 0; x < width - 1; x++)
    {
        for (int y = 0; y < height - 1; y++)
        {
            int maxSize = Math.Min(width - x - 1, height - y - 1);
            for (int size = 1; size <= maxSize; size++)
            {
                int maxRotations = withRotations ? size - 1 : 0;
                for (int rotation = 0; rotation <= maxRotations; rotation++)
                {
                    if (IsSquare(map, x, y, size, rotation))
                    {
                        yield return true;
                    }
                }
            }
        }
    }
}

string[] map = File.ReadAllLines("input");

Console.WriteLine(FindSquares(map, false).Count());
Console.WriteLine(FindSquares(map, true).Count());
