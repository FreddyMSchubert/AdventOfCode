/*
	Assume its doable in 1,2,3,4,... instructions, loop up.
	make an array with length instructionCount
	loop from 0 to -(instructionCount - 1) as the repeating section start index
	now, go through the line, write every color into the array, if theres any clashes continue, if it all works fill empty spots randomly and send

	6009 too low
	7214 too low
*/

string[] lines = File.ReadAllLines("/Users/freddy/AdventOfCode/2026/Day04/input.txt");

int totalRequiredInstructions = 0;
string fullLine = "";
foreach (string line in lines)
{
	fullLine += line;
}

Console.WriteLine("Line: " + fullLine);
bool done = false;
for (int assumedInstructionCount = 1; assumedInstructionCount <= fullLine.Length && !done; assumedInstructionCount++)
{
	Console.WriteLine("\tAssuming {0} instructions needed.", assumedInstructionCount);
	char[] instructions = new char[assumedInstructionCount];
	bool clash = false;
	for (int i = 0; i < fullLine.Length && !clash; i++)
	{
		char color = fullLine[i];
		if (color == '?') continue;
		int indexInInstructions = i % assumedInstructionCount;
		if (instructions[indexInInstructions] == '\0' || instructions[indexInInstructions] == color)
			instructions[indexInInstructions] = color;
		else
		{
			clash = true;
			Console.WriteLine("\tThat didn't work. Trying to place color {0}, index in fullLine is {1} so trying to place it at {2}, but theres already {3} there.", color, i, indexInInstructions, instructions[indexInInstructions]);
		}
	}
	if (!clash)
	{
		totalRequiredInstructions += assumedInstructionCount;
		done = true;
		Console.WriteLine("\tThat worked, fullLine done! Repeats with pattern {0}!", getCharArrAsFilledString(instructions));
		break;
	}
}

// 0, 0, 3 => 0
// -1, 0, 3 => 1
int getIndexInInstructions(int assumentRepeatSectionStartIndex, int index, int assumedInstructionCount)
{
	return (index + Math.Abs(assumentRepeatSectionStartIndex)) % assumedInstructionCount;
}

string getCharArrAsFilledString(char[] partiallyEmptyCharArr)
{
	for (int i = 0; i < partiallyEmptyCharArr.Length; i++)
	{
		if (partiallyEmptyCharArr[i] == '\0')
			partiallyEmptyCharArr[i] = 'x';
	}
	return new string(partiallyEmptyCharArr);
}

Console.WriteLine("Total Required Instructions: " + totalRequiredInstructions);
