// Who needs input parsing?
string seed = "smqnhbjc";
long passwordStart = 1531;
long passwordLength = 16;

passwordStart += 100000000000000;
string finalPassword = "";

/*
	For each digit in the password:
	1. check which generation step it was added in
	2. determine position in generation & unreverse it
	3. now you have the position that digit was previously copied from. go back to step 1 with that and repeat until the source of it in the seed is found.
*/

for (long i = 0; i < passwordLength; i++)
{
	long position = passwordStart + i;
	while (position > seed.Length)
	{
		long generationStep = getGenerationStepOf(position);
		long generationStringLength = getStringLengthAtGeneration(generationStep);
		position = generationStep + (generationStringLength - position);
	}
	finalPassword += seed[(int)position - 1];
}

Console.WriteLine(finalPassword);

long getGenerationStepOf(long position)
{
	double stepCount =
		(Math.Sqrt(8.0 * (position - seed.Length) + 1) - 1) / 2;
	return (long)Math.Ceiling(stepCount);
}

long getStringLengthAtGeneration(long generation)
{
	return (generation * (generation + 1) / 2) + seed.Length;
}
