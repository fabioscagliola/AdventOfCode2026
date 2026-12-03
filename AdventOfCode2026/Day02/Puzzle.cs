using System.Text;

namespace com.fabioscagliola.AdventOfCode2026.Day02;


abstract class Puzzle
{
    int position = 0;
    int distance = 0;

    protected string waypointList = "roygbv";

    protected object Solve(string input, Func<string, string> func)
    {
        input = func(input);
        foreach (var waypoint in input)
        {
            GoToWaypoint(waypoint);
            distance = position;
        }

        return distance;
    }

    void GoToWaypoint(char waypoint)
    {
        position = waypointList.IndexOf(waypoint, position + 1);
        if (position != -1)
            return;
        position = waypointList.Length - 1;
        waypointList += waypointList;
        GoToWaypoint(waypoint);
    }
}

class Puzzle1 : Puzzle, ISolvable
{
    public object Solve(string input)
    {
        return Solve(input, x => x);
    }
}

class Puzzle2 : Puzzle, ISolvable
{
    public object Solve(string input)
    {
        return Solve(input, Optimize);
    }

    string Optimize(string input)
    {
        var stringBuilder = new StringBuilder(input.Length);

        var counts = new int[waypointList.Length];

        foreach (var waypoint in input)
            counts[waypointList.IndexOf(waypoint)]++;

        var position = 0;

        for (var i = 0; i < input.Length; i++)
        {
            var bestPosition = -1;
            var bestDistance = -1;

            for (var targetPosition = 0; targetPosition < counts.Length; targetPosition++)
            {
                if (counts[targetPosition] == 0)
                    continue;

                var targetDistance = (targetPosition - position + counts.Length) % counts.Length;

                if (targetDistance == 0)
                    targetDistance = counts.Length;

                if (targetDistance > bestDistance)
                {
                    bestPosition = targetPosition;
                    bestDistance = targetDistance;
                }
            }

            position = bestPosition;
            counts[position]--;
            stringBuilder.Append(waypointList[position]);
        }

        return stringBuilder.ToString();
    }
}

