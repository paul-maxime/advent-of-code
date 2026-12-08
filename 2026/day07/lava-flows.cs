List<(string item, string clue)> clues = File.ReadAllLines("input")
    .Select(line => line.Split(" is "))
    .Select(data => (data[0], data[1]))
    .ToList();

Dictionary<string, (int x, int y)> locations = [];

static (int x, int y) ParseCoordinates(string coordinates)
{
    int[] parts = coordinates.Split(",").Select(int.Parse).ToArray();
    return (parts[0], parts[1]);
}

(int x, int y)? WhereIs(string item)
{
    if (locations.TryGetValue(item, out var cachedLocation)) return cachedLocation;

    (int x, int y) location = (0, 0);

    foreach (string clue in clues.Where(x => x.item == item).Select(x => x.clue))
    {
        if (clue.Contains("at"))
        {
            location = ParseCoordinates(clue[3..]);
        }
        else if (clue.Contains("from"))
        {
            string[] parts = clue.Split(" from ");
            var from = WhereIs(parts[1]);
            if (from == null) continue;
            (int deltaX, int deltaY) = ParseCoordinates(parts[0]);
            location = (from.Value.x + deltaX, from.Value.y + deltaY);
        }
        else if (clue.Contains("between"))
        {
            string[] parts = clue.Replace("between ", "").Split(" and ");
            var a = WhereIs(parts[0]);
            if (a == null) continue;
            var b = WhereIs(parts[1]);
            if (b == null) continue;
            location = ((a.Value.x + b.Value.x) / 2, (a.Value.y + b.Value.y) / 2);
        }
        else
        {
            throw new Exception($"no idea what {clue} is");
        }

        locations[item] = location;
        return location;
    }

    return null;
}

void FindUsingSolver(string search)
{
    var context = new Microsoft.Z3.Context();
    var solver = context.MkSolver();

    Dictionary<string, Microsoft.Z3.RealExpr> expressions = [];

    Microsoft.Z3.RealExpr GetOrCreateExpression(Microsoft.Z3.Context context, string name)
    {
        if (expressions.TryGetValue(name, out var existingExpr))
        {
            return existingExpr;
        }
        var expr = context.MkRealConst(name);
        expressions[name] = expr;
        return expr;
    }

    foreach ((string item, string clue) in clues)
    {
        if (clue.Contains("at"))
        {
            var location = ParseCoordinates(clue[3..]);
            solver.Add(context.MkEq(GetOrCreateExpression(context, $"{item}_X"), context.MkReal(location.x)));
            solver.Add(context.MkEq(GetOrCreateExpression(context, $"{item}_Y"), context.MkReal(location.y)));
        }
        else if (clue.Contains("from"))
        {
            string[] parts = clue.Split(" from ");
            (int deltaX, int deltaY) = ParseCoordinates(parts[0]);
            string from = parts[1];

            solver.Add(context.MkEq(GetOrCreateExpression(context, $"{item}_X"), GetOrCreateExpression(context, $"{from}_X") + deltaX));
            solver.Add(context.MkEq(GetOrCreateExpression(context, $"{item}_Y"), GetOrCreateExpression(context, $"{from}_Y") + deltaY));
        }
        else if (clue.Contains("between"))
        {
            string[] parts = clue.Replace("between ", "").Split(" and ");
            var betweenA = parts[0];
            var betweenB = parts[1];

            solver.Add(context.MkEq(GetOrCreateExpression(context, $"{item}_X"), (GetOrCreateExpression(context, $"{betweenA}_X") + GetOrCreateExpression(context, $"{betweenB}_X")) / 2));
            solver.Add(context.MkEq(GetOrCreateExpression(context, $"{item}_Y"), (GetOrCreateExpression(context, $"{betweenA}_Y") + GetOrCreateExpression(context, $"{betweenB}_Y")) / 2));
        }
        else
        {
            throw new Exception($"no idea what {clue} is");
        }
    }

    if (solver.Check() != Microsoft.Z3.Status.SATISFIABLE)
    {
        throw new Exception("Cannot solve I'm sad");
    }

    var model = solver.Model;

    Console.WriteLine($"{model.Eval(expressions[search + "_X"])},{model.Eval(expressions[search + "_Y"])}");
}

Console.WriteLine(WhereIs("SHOVEL")); // for posterity
FindUsingSolver("SHOVEL");
FindUsingSolver("X");
