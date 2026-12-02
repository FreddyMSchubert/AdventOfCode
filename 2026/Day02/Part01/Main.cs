var instructions = File.ReadAllLines("/Users/freddy/AdventOfCode/2026/Day02/input.txt")[0];
char[] waypointPattern = ['r', 'o', 'y', 'g', 'b', 'v']; // red, orange, yellow, green, blue, violet
int stepsTaken = 0;
int currCharIndex = 0; // selected char index in waypoint pattern

foreach (char instruction in instructions)
{
	int instructionIndex = waypointPattern.IndexOf(instruction);

	if (instructionIndex > currCharIndex)
		stepsTaken += instructionIndex - currCharIndex;
	else
		stepsTaken += 6 - currCharIndex + instructionIndex;

	currCharIndex = instructionIndex;
}

Console.WriteLine("Steps taken: " + stepsTaken);
