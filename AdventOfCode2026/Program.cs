#nullable disable

using System.Reflection;

namespace com.fabioscagliola.AdventOfCode2026;

internal interface ISolvable
{
    object Solve(string input);
}

internal class Program
{
    internal static void Main(string[] args)
    {
        var assembly = Assembly.GetExecutingAssembly();

        var typeList = assembly.GetTypes().Where(type => type.GetInterface(nameof(ISolvable)) != null).ToList();

        typeList.Sort((a, b) => a.FullName!.CompareTo(b.FullName));

        foreach (var type in typeList)
        {
            var path = type.Namespace!.Split('.').Last();

            var input = File.ReadAllText(Path.Combine(path, "Input1.txt"));

            var solvable = (ISolvable)Activator.CreateInstance(type);

            Console.WriteLine($"{type.FullName}: {solvable!.Solve(input)}");
        }
    }
}
