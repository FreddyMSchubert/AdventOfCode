/*
	read input into 2darr
	loop through each row and col, for each cell
		assume that cell is a top left rect corner
		loop to the right, for every tree in that row, assume its a top right corner
			check if theres trees at the right positions below, if so, +1
*/

string[] lines = File.ReadAllLines("/Users/freddy/AdventOfCode/2026/Day03/input.txt");

int height = lines.Length;
int width = lines[0].Length;

bool[,] map = new bool[height, width];

for (int y = 0; y < height; y++)
{
	for (int x = 0; x < width; x++)
	{
		map[y, x] = lines[y][x] == '#';
	}
}

int totalSquares = 0;

for (int y = 0; y < height; y++)
{
	for (int x = 0; x < width; x++)
	{
		if (!map[y, x]) continue;

		for (int x2 = x + 1; x2 < width; x2++)
		{
			if (!map[y, x2]) continue;

			int squareSize = x2 - x;
			if (y + squareSize >= height) continue;
			if (map[y + squareSize, x] && map[y + squareSize, x2]) totalSquares++;
		}
	}
}

Console.WriteLine("Total Squares: " + totalSquares);
