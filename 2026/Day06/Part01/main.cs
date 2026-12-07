using System.Net;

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

		graph.PrintGraph();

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
	}
}
