// Who needs input parsing?
string seed = "smqnhbjc";
int passwordStart = 1531;
int passwordLength = 16;

Console.WriteLine("After step 0, the seed is " + seed);

for (int n = 1; seed.Length < passwordStart + passwordLength; n++)
{
	string copyLetters = seed.Substring(n - 1, n);
	
	char[] array = copyLetters.ToCharArray();
	Array.Reverse(array);
	seed += new string(array);

	Console.WriteLine("After step " + n + ", the seed is " + seed);
}

Console.WriteLine("The password is " + seed.Substring(passwordStart - 1, passwordLength));
