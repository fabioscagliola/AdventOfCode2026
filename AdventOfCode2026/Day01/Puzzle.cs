namespace com.fabioscagliola.AdventOfCode2026.Day01;

abstract class Puzzle
{
    protected static object Solve(string input, Func<IDictionary<int, int>, IEnumerable<int>> sorter)
    {
        var idList = new Dictionary<int, int>();

        using StringReader stringReader = new(input);

        while (true)
        {
            var line = stringReader.ReadLine();

            if (line == null)
                break;

            var id = int.Parse(line);

            if (!idList.ContainsKey(id))
                idList[id] = 0;

            idList[id]++;
        }

        var result = 1;

        foreach (var id in sorter(idList).Take(3))
            result *= id;

        return result;
    }
}

class Puzzle1 : Puzzle, ISolvable
{
    public object Solve(string input)
    {
        return Solve(input, idList => idList.OrderByDescending(x => x.Value).Select(x => x.Key));
    }
}

class Puzzle2 : Puzzle, ISolvable
{
    public object Solve(string input)
    {
        return Solve(input, idList => idList.OrderBy(x => x.Value).Select(x => x.Key));
    }
}

