using System.Text.RegularExpressions;

Regex regexAbsolute = new Regex(@"([A-Z]+) is at ([+-]?\d+),([+-]?\d+)");
Regex regexRelative = new Regex(@"([A-Z]+) is ([+-]?\d+),([+-]?\d+) from ([A-Z]+)");
Regex regexBetween = new Regex(@"([A-Z]+) is between ([A-Z]+) and ([A-Z]+)");

List<string> lines = File.ReadAllLines("/Users/freddy/AdventOfCode/2026/Day07/input.txt").ToList();

Dictionary<string, (int x, int y)> locations = new Dictionary<string, (int x, int y)>();

while (true)
{
	int previousCount = lines.Count;

	for (int i = 0; i < lines.Count; i++)
	{
		string line = lines[i];

		Match matchAbs = regexAbsolute.Match(line);
		if (matchAbs.Success)
			if (tryResolveAbsolute(matchAbs.Groups[1].Value, int.Parse(matchAbs.Groups[2].Value), int.Parse(matchAbs.Groups[3].Value)))
				lines.RemoveAt(i--);

		Match matchRel = regexRelative.Match(line);
		if (matchRel.Success)
			if (tryResolveRelative(matchRel.Groups[1].Value, int.Parse(matchRel.Groups[2].Value), int.Parse(matchRel.Groups[3].Value), matchRel.Groups[4].Value))
				lines.RemoveAt(i--);

		Match matchBet = regexBetween.Match(line);
		if (matchBet.Success)
			if (tryResolveBetween(matchBet.Groups[1].Value, matchBet.Groups[2].Value, matchBet.Groups[3].Value))
				lines.RemoveAt(i--);
	}

	if (lines.Count == previousCount)
	{
		Console.WriteLine("Resolved all rules");
		break;
	}
}

Console.WriteLine("SHOVEL is at " + locations["SHOVEL"].x + "," + locations["SHOVEL"].y);
Console.WriteLine("X is at " + locations["X"].x + "," + locations["X"].y);

bool tryResolveAbsolute(string location, int x, int y)
{
	locations[location] = (x, y);
	return true;
}

bool tryResolveRelative(string location1, int xOffset, int yOffset, string location2)
{
	if (!locations.ContainsKey(location2)) return false;
	locations[location1] = (locations[location2].x + xOffset, locations[location2].y + yOffset);
	return true;
}

bool tryResolveBetween(string location, string location1, string location2)
{
	if (!locations.ContainsKey(location1) || !locations.ContainsKey(location2)) return false;

	locations[location] = (
		(locations[location1].x + locations[location2].x) / 2,
		(locations[location1].y + locations[location2].y) / 2
	);

	return true;
}
