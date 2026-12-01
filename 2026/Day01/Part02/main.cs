Dictionary<int, int> occurrences = new Dictionary<int, int>();

var lines = File.ReadAllLines("/Users/freddy/AdventOfCode/2026/Day01/input.txt");

foreach (var line in lines)
{
    int nbr = Convert.ToInt32(line);
	occurrences[nbr] = occurrences.GetValueOrDefault(nbr) + 1;
}

var sorted = occurrences.OrderBy(x => x.Value);

Console.WriteLine("Lowest 3 occurrences multiplied: " + sorted.ElementAt(0).Key * sorted.ElementAt(1).Key * sorted.ElementAt(2).Key);
