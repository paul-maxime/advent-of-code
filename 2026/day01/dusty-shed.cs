List<long> ids = File.ReadAllLines("input").Select(long.Parse).ToList();

var groups = ids.GroupBy(id => id)
    .Select(group => (value: group.Key, count: group.Count()))
    .OrderByDescending(group => group.count)
    .ToList();

Console.WriteLine(groups[0].value * groups[1].value * groups[2].value);
Console.WriteLine(groups[^1].value * groups[^2].value * groups[^3].value);
