HashSet<int> reachableNbrs = new HashSet<int>();

bool example_dataset = false;

void checkFurtherVariations(int currNum)
{
	if (currNum > 9999) return;
	if (reachableNbrs.Contains(currNum)) return;
	reachableNbrs.Add(currNum);

	if (example_dataset)
	{
		checkFurtherVariations((currNum * 10) + 9);
		checkFurtherVariations(currNum * 9);
		if (currNum != 0)
			checkFurtherVariations(currNum / 2);
		checkFurtherVariations(replaceDigits(currNum, '1', '9'));
		checkFurtherVariations(toOctal(currNum));
		if (currNum != 0)
			checkFurtherVariations(currNum / 10);
	}
	else
	{
		checkFurtherVariations((currNum * 10) + 6);
		if (currNum != 0)
			checkFurtherVariations(currNum / 10);
		checkFurtherVariations(currNum * 8);
		checkFurtherVariations((currNum * 10) + 9);
		checkFurtherVariations(replaceDigits(currNum, '1', '9'));
		checkFurtherVariations(replaceDigits(currNum, '0', '4'));
		if (currNum != 0)
			checkFurtherVariations(currNum / 3);
		checkFurtherVariations(currNum * 9);
		checkFurtherVariations(toOctal(currNum));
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

checkFurtherVariations(0);

int reachableNbrsSum = 0;
foreach (int nbr in reachableNbrs)
{
	reachableNbrsSum += nbr;
	Console.WriteLine("+ " + nbr);
}
Console.WriteLine("All reachable nbrs: " + reachableNbrsSum);
