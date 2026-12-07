using System.Net;

/*
	48,36 wrong
*/

public class Graph<T> where T : notnull
{
	public readonly Dictionary<T, List<T>> adjacencyList
		= new();

	public void AddVertex(T vertex)
	{
		if (!adjacencyList.ContainsKey(vertex))
			adjacencyList[vertex] = new List<T>();
	}

	public void AddEdge(T source, T destination)
	{
		AddVertex(source);
		AddVertex(destination);

		adjacencyList[source].Add(destination);
		adjacencyList[destination].Add(source);
	}

	public void PrintGraph()
	{
		foreach (var vertex in adjacencyList)
		{
			Console.WriteLine(
				$"{vertex.Key} -> {string.Join(", ", vertex.Value)}"
			);
		}
	}
}

public class MainClass
{
	static void traverse(Graph<int> graph, ref Dictionary<int, int> distances, int currVertex, int currDist)
	{
		if (distances.ContainsKey(currVertex) && distances[currVertex] <= currDist) return;
		distances[currVertex] = currDist;

		foreach (int connection in graph.adjacencyList[currVertex])
		{
			traverse(graph, ref distances, connection, currDist + 1);
		}
	}

	static void Main()
	{
		string[] lines = File.ReadAllLines("/Users/freddy/AdventOfCode/2026/Day06/input.txt");

		Graph<int> graph = new Graph<int>();

		foreach (string line in lines)
		{
			string[] parts = line.Split("-");
			int origin = Convert.ToInt32(parts[0]);
			
			string[] edges = parts[1].Split(",");
			foreach (string edge in edges)
			{
				graph.AddEdge(origin, Convert.ToInt32(edge));
			}
		}

		// determine center
		// 1. find corners
		// 2. loop recursively from corners, storing distance to nearest corner

		Dictionary<int, int> distances = new Dictionary<int, int>();

		foreach (var vertex in graph.adjacencyList)
		{
			if (vertex.Value.Count == 2) // corner
			{
				traverse(graph, ref distances, vertex.Key, 0);
			}
		}

		int maxDistance = 0;
		int maxDistanceVertex = -1;
		foreach (var distance in distances)
		{
			Console.WriteLine("- vertex " + distance.Key + " is " + distance.Value + " away from nearest corner");
			if (distance.Value > maxDistance)
			{
				maxDistance = distance.Value;
				maxDistanceVertex = distance.Key;
			}
		}

		Console.WriteLine(maxDistanceVertex);

		// Part 2 / find 2026
		// 1. RECONSTRUCT GRID
		/*
			start at any corner
			walk along the edge, only going to vertices with 3 neighbours
			once the first edge is done, move down, each vertex has 1 neighbour that isnt assigned yet.
		*/
		Dictionary<int, Tuple<int, int>> customCoordSys = new Dictionary<int, Tuple<int, int>>();
		
		// 1. Find corner
		KeyValuePair<int, Tuple<int, int>> corner1 = new KeyValuePair<int, Tuple<int, int>>();
		foreach (var vertex in graph.adjacencyList)
		{
			if (vertex.Value.Count == 2)
			{
				corner1 = new KeyValuePair<int, Tuple<int, int>>(vertex.Key, new Tuple<int, int>(0, 0));
				customCoordSys.Add(corner1.Key, corner1.Value);
				break;
			}
		}

		// 2. Walk along path horizontally assigning coordinates
		KeyValuePair<int, Tuple<int, int>> currVert = corner1;
		while (true)
		{
			List<int> adjacents = graph.adjacencyList[currVert.Key];
			if (adjacents.Count == 2 && currVert.Key != corner1.Key) break;

			foreach (int adjacent in adjacents)
			{
				if (graph.adjacencyList[adjacent].Count > 3) continue; // dont go down
				if (customCoordSys.ContainsKey(adjacent)) continue; // dont go back

				currVert = new KeyValuePair<int, Tuple<int, int>>(adjacent, new Tuple<int, int>(0, currVert.Value.Item2 + 1));
				customCoordSys.Add(currVert.Key, currVert.Value);

				break;
			}
		}

		// 3. resolve the other coordinates
		bool changeDone = true;
		while (changeDone)
		{
			changeDone = false;
			foreach (var coordinate in customCoordSys.ToList())
			{
				// if it has only 1 unplaced adjacent, place that below
				List<int> adjacents = graph.adjacencyList[coordinate.Key];
				int unplacedAdjacentsCount = 0;
				int adjacentId = -1;
				foreach (int adjacent in adjacents)
				{
					if (!customCoordSys.ContainsKey(adjacent))
					{
						unplacedAdjacentsCount++;
						adjacentId = adjacent;
					}
				}
				if (unplacedAdjacentsCount == 1)
				{
					changeDone = true;
					customCoordSys.Add(adjacentId, new Tuple<int, int>(coordinate.Value.Item1 + 1, coordinate.Value.Item2));
				}
			}
		}

		Console.WriteLine("all coordiante positions resolved");
		printCoordinateSystem(customCoordSys);

		// GRID POSTIONING (defining the 1 id as the root)
		coordinatesAreInCorrectPositions(customCoordSys, 0, false);
		coordinatesAreInCorrectPositions(customCoordSys, 0, true);
		coordinatesAreInCorrectPositions(customCoordSys, 90, false);
		coordinatesAreInCorrectPositions(customCoordSys, 90, true);
		coordinatesAreInCorrectPositions(customCoordSys, 180, false);
		coordinatesAreInCorrectPositions(customCoordSys, 180, true);
		coordinatesAreInCorrectPositions(customCoordSys, 270, false);
		coordinatesAreInCorrectPositions(customCoordSys, 270, true);
	}

	static bool coordinatesAreInCorrectPositions(Dictionary<int, Tuple<int, int>> coords, int rot, bool flip)
	{
		Dictionary<int, Tuple<int, int>> copy = new Dictionary<int, Tuple<int, int>>(coords);
		Tuple<int, int> coord1 = copy[1];

		// move grid so coord1 is at 0
		foreach (var coord in copy)
		{
			Tuple<int, int> newCoords = coord.Value;
			newCoords = new Tuple<int, int>(newCoords.Item1 - coord1.Item1, newCoords.Item2 - coord1.Item2);

			switch (rot)
			{
				case 90:
					newCoords = new Tuple<int, int>(
						newCoords.Item2, -newCoords.Item1);
					break;

				case 180:
					newCoords = new Tuple<int, int>(
						-newCoords.Item1, -newCoords.Item2);
					break;

				case 270:
					newCoords = new Tuple<int, int>(
						-newCoords.Item2, newCoords.Item1);
					break;
			}

			if (flip)
			{
				newCoords = new Tuple<int, int>(
					-newCoords.Item1, newCoords.Item2);
			}

			newCoords = new Tuple<int, int>(newCoords.Item1 + 30, newCoords.Item2 + 47);
			copy[coord.Key] = newCoords;
		}

		bool secondCorrect = copy[2].Equals(new Tuple<int, int>(59, 29));
		Console.WriteLine("second is correct: " + secondCorrect);
		if (secondCorrect)
		{
			Tuple<int, int> pos2026 = copy[2026];
			Console.WriteLine(pos2026.Item2 + "," + pos2026.Item1);
		}
		return secondCorrect;
	}

	static void printCoordinateSystem(Dictionary<int, Tuple<int, int>> coords)
	{
		var grid = coords.ToDictionary(p => p.Value, p => p.Key);

		int minX = grid.Keys.Min(p => p.Item2);
		int maxX = grid.Keys.Max(p => p.Item2);
		int minY = grid.Keys.Min(p => p.Item1);
		int maxY = grid.Keys.Max(p => p.Item1);

		for (int y = minY; y <= maxY; y++)
		{
			for (int x = minX; x <= maxX; x++)
			{
				int idAtCoord = grid[new Tuple<int, int>(y, x)];
				Console.Write($"{idAtCoord,6},");
			}
			Console.WriteLine();
		}
	}
}
