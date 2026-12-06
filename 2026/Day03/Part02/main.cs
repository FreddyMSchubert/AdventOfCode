/*
	like part 1, but now you scan for a second corner anywhere to the bottom right of the first found corner
	then try and find a square based on that
	
	or if that gets too hard and annoying just find every square 4 times and store them in a set to find unique rectangles, less optimal

	1729 too high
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

for (int tl_y = 0; tl_y < height; tl_y++)
{
	for (int tl_x = 0; tl_x < width; tl_x++)
	{
		if (!map[tl_y, tl_x]) continue;

		totalSquares += squareCountFromRoot(tl_x, tl_y);
	}
}

int squareCountFromRoot(int tl_x, int tl_y)
{
	int squareCount = 0;

	for (int tr_y = tl_y; tr_y < height; tr_y++)
	{
		for (int tr_x = tl_x + 1; tr_x < width; tr_x++)
		{
			if (tl_x == tr_x && tl_y == tr_y) continue;
			if (!map[tr_y, tr_x]) continue;

			if (doTheseTopCornersMakeASquare(tl_x, tl_y, tr_x, tr_y))
				squareCount++;
		}
	}

	return squareCount;
}

/*
		.#...
		....#
		.....
		#....
		...#.

	this square would be:
	forward: 3
	right: 1
*/

bool hasTree(int x, int y)
{
	if (x < 0 || x >= width) return false;
	if (y < 0 || y >= height) return false;
	return map[y, x];
}
bool doTheseTopCornersMakeASquare(int tl_x, int tl_y, int tr_x, int tr_y)
{
	int forward = tr_x - tl_x;
	int right = tr_y - tl_y;

	int br_x = tr_x - right;
	int br_y = tr_y + forward;

	int bl_x = tl_x - right;
	int bl_y = tl_y + forward;

	// 1. bottom right corner there?
	if (!hasTree(tr_x - right, tr_y + forward))
	{
		Console.WriteLine("FAILURE: No squ found at [{0},{1}] [{2},{3}] [{4},{5}] [{6},{7}]", tl_x, tl_y, tr_x, tr_y, bl_x, bl_y, br_x, br_y);
		return false;
	}

	// 1. bottom left corner there?
	if (!hasTree(tl_x - right, tl_y + forward))
	{
		Console.WriteLine("FAILURE: No squ found at [{0},{1}] [{2},{3}] [{4},{5}] [{6},{7}]", tl_x, tl_y, tr_x, tr_y, bl_x, bl_y, br_x, br_y);
		return false;
	}

	Console.WriteLine("SUCCESS: Square found at [{0},{1}] [{2},{3}] [{4},{5}] [{6},{7}]", tl_x, tl_y, tr_x, tr_y, bl_x, bl_y, br_x, br_y);

	return true;
}

Console.WriteLine("Total Squares: " + totalSquares);
