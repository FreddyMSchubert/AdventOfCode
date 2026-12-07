#:package Microsoft.Z3@4.12.2

using System.Text.RegularExpressions;

using Microsoft.Z3;

using var ctx = new Context();
using var solver = ctx.MkSolver("QF_LIA");

Regex regexAbsolute = new Regex(@"([A-Z]+) is at ([+-]?\d+),([+-]?\d+)");
Regex regexRelative = new Regex(@"([A-Z]+) is ([+-]?\d+),([+-]?\d+) from ([A-Z]+)");
Regex regexBetween = new Regex(@"([A-Z]+) is between ([A-Z]+) and ([A-Z]+)");

List<string> lines = File.ReadAllLines("C:/Users/mcram/AdventOfCode/2026/Day07/input.txt").ToList();

Dictionary<string, (IntExpr x, IntExpr y)> locations = new();

while (true)
{
	int previousCount = lines.Count;

	for (int i = 0; i < lines.Count; i++)
	{
		string line = lines[i];

		Match matchAbs = regexAbsolute.Match(line);
		if (matchAbs.Success)
			tryResolveAbsolute(matchAbs.Groups[1].Value, int.Parse(matchAbs.Groups[2].Value), int.Parse(matchAbs.Groups[3].Value));

		Match matchRel = regexRelative.Match(line);
		if (matchRel.Success)
			tryResolveRelative(matchRel.Groups[1].Value, int.Parse(matchRel.Groups[2].Value), int.Parse(matchRel.Groups[3].Value), matchRel.Groups[4].Value);

		Match matchBet = regexBetween.Match(line);
		if (matchBet.Success)
			tryResolveBetween(matchBet.Groups[1].Value, matchBet.Groups[2].Value, matchBet.Groups[3].Value);
	}

	if (lines.Count == previousCount)
		break;
}

void tryResolveAbsolute(string location, int x, int y)
{
	RealExpr locationX = ctx.MkRealConst(location + "x");
	RealExpr locationY = ctx.MkRealConst(location + "y");
	solver.Assert(ctx.MkEq(locationX, ctx.MkReal(x)));
	solver.Assert(ctx.MkEq(locationY, ctx.MkReal(y)));
}

void tryResolveRelative(string location1, int xOffset, int yOffset, string location2)
{
	RealExpr location1X = ctx.MkRealConst(location1 + "x");
	RealExpr location1Y = ctx.MkRealConst(location1 + "y");
	RealExpr location2X = ctx.MkRealConst(location2 + "x");
	RealExpr location2Y = ctx.MkRealConst(location2 + "y");
	solver.Assert(ctx.MkEq(location1X, ctx.MkAdd(ctx.MkReal(xOffset), location2X)));
	solver.Assert(ctx.MkEq(location1Y, ctx.MkAdd(ctx.MkReal(yOffset), location2Y)));
}

void tryResolveBetween(string locationMiddle, string locationLeft, string locationRight)
{
	RealExpr locationLeftX = ctx.MkRealConst(locationLeft + "x");
	RealExpr locationLeftY = ctx.MkRealConst(locationLeft + "y");
	RealExpr locationMiddleX = ctx.MkRealConst(locationMiddle + "x");
	RealExpr locationMiddleY = ctx.MkRealConst(locationMiddle + "y");
	RealExpr locationRightX = ctx.MkRealConst(locationRight + "x");
	RealExpr locationRightY = ctx.MkRealConst(locationRight + "y");

	solver.Assert(ctx.MkEq(ctx.MkMul(locationMiddleX, ctx.MkReal(2)), ctx.MkAdd(locationLeftX, locationRightX)));
	solver.Assert(ctx.MkEq(ctx.MkMul(locationMiddleY, ctx.MkReal(2)), ctx.MkAdd(locationLeftY, locationRightY)));
}

Console.WriteLine(solver);

Status status = solver.Check();
Console.WriteLine(status);
if (status == Status.UNKNOWN)
{
	Console.WriteLine(solver.ReasonUnknown);
}

RealExpr x = ctx.MkRealConst("Xx");
RealExpr y = ctx.MkRealConst("Xy");

Console.WriteLine("X is at " + solver.Model.Evaluate(x) + " " + solver.Model.Evaluate(y));
