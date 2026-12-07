HashSet<int> reachableNbrs = new HashSet<int>();

bool example_dataset = false;

// depth = 0,1,2
void checkFurtherVariations(int depth, int currNum)
{
	if (depth > 3) return;
	reachableNbrs.Add(currNum);

	if (example_dataset)
	{
		checkFurtherVariations(depth + 1, (currNum * 10) + 9);
		checkFurtherVariations(depth + 1, currNum * 9);
		if (currNum != 0)
			checkFurtherVariations(depth + 1, currNum / 2);
		checkFurtherVariations(depth + 1, replaceDigits(currNum, '1', '9'));
		checkFurtherVariations(depth + 1, toOctal(currNum));
		if (currNum != 0)
			checkFurtherVariations(depth + 1, currNum / 10);
	}
	else
	{
		checkFurtherVariations(depth + 1, (currNum * 10) + 6);
		if (currNum != 0)
			checkFurtherVariations(depth + 1, currNum / 10);
		checkFurtherVariations(depth + 1, currNum * 8);
		checkFurtherVariations(depth + 1, (currNum * 10) + 9);
		checkFurtherVariations(depth + 1, replaceDigits(currNum, '1', '9'));
		checkFurtherVariations(depth + 1, replaceDigits(currNum, '0', '4'));
		if (currNum != 0)
			checkFurtherVariations(depth + 1, currNum / 3);
		checkFurtherVariations(depth + 1, currNum * 9);
		checkFurtherVariations(depth + 1, toOctal(currNum));
	}
}

int replaceDigits(int nbr, char toReplace, char replacement)
{
	char[] str = nbr.ToString().ToCharArray();
	for (int i = 0; i < str.Length; i++)
	{
		char c = str[i];
		if (c == toReplace)
			str[i] = replacement;
	}

	return Convert.ToInt32(new string(str));
}
int toOctal(int nbr)
{
	string newNbr = Convert.ToString(nbr, 8);
	return Convert.ToInt32(newNbr);
}

checkFurtherVariations(0, 0);

int reachableNbrsSum = 0;
foreach (int nbr in reachableNbrs)
{
	reachableNbrsSum += nbr;
	Console.WriteLine("+ " + nbr);
}
Console.WriteLine("All reachable nbrs: " + reachableNbrsSum);
