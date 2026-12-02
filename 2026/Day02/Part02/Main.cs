var instructions = File.ReadAllLines("/Users/freddy/AdventOfCode/2026/Day02/input.txt")[0];
Dictionary<char, int> instrCount = new Dictionary<char, int>();
foreach (char instruction in instructions)
{
	instrCount[instruction] = instrCount.GetValueOrDefault(instruction) + 1;
}

char[] waypointPattern = ['r', 'o', 'y', 'g', 'b', 'v']; // red, orange, yellow, green, blue, violet
int stepsTaken = 0;
int currCharIndex = 0; // selected char index in waypoint pattern

bool done = false;
while (!done)
{
	int bestPossibleStepIndex = currCharIndex;
	while (instrCount.GetValueOrDefault(waypointPattern[bestPossibleStepIndex]) <= 0)
	{
		bestPossibleStepIndex--;
		if (bestPossibleStepIndex < 0) bestPossibleStepIndex += waypointPattern.Count();
		if (bestPossibleStepIndex == currCharIndex)
		{
			done = true;
			break;
		}
	}
	if (done) break;

	char nextWaypoint = waypointPattern[bestPossibleStepIndex];
	instrCount[nextWaypoint]--;

	if (bestPossibleStepIndex > currCharIndex)
		stepsTaken += bestPossibleStepIndex - currCharIndex;
	else
		stepsTaken += waypointPattern.Count() - currCharIndex + bestPossibleStepIndex;

	currCharIndex = bestPossibleStepIndex;
}

Console.WriteLine("Steps taken: " + stepsTaken);
