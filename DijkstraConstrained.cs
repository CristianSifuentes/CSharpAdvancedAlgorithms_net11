namespace CSharpAdvancedAlgorithms;

public static class DijkstraConstrained
{
    public static int FindCheapestPath(int nodeCount, List<(int To, int Cost)>[] graph, int src, int dst, int maxStops)
    {
        var pq = new PriorityQueue<(int Node, int StopsLeft, int Cost), int>();
        var bestStopsAtNode = new int[nodeCount];
        Array.Fill(bestStopsAtNode, -1);

        pq.Enqueue((src, maxStops, 0), 0);

        while (pq.TryDequeue(out var state, out _))
        {
            if (state.Node == dst)
                return state.Cost;

            if (state.StopsLeft <= bestStopsAtNode[state.Node])
                continue;

            bestStopsAtNode[state.Node] = state.StopsLeft;

            if (state.StopsLeft == 0)
                continue;

            foreach (var (to, cost) in graph[state.Node])
            {
                int nextCost = state.Cost + cost;
                pq.Enqueue((to, state.StopsLeft - 1, nextCost), nextCost);
            }
        }

        return -1;
    }

    public static void RunDemo()
    {
        const int n = 4;
        var graph = new List<(int To, int Cost)>[n];
        for (int i = 0; i < n; i++) graph[i] = new List<(int, int)>();

        graph[0].Add((1, 100));
        graph[1].Add((2, 100));
        graph[2].Add((3, 100));
        graph[0].Add((2, 500));

        int costWith1Stop = FindCheapestPath(n, graph, src: 0, dst: 3, maxStops: 2); // 0 -> 2 -> 3
        int costWith2Stops = FindCheapestPath(n, graph, src: 0, dst: 3, maxStops: 3); // 0 -> 1 -> 2 -> 3

        Console.WriteLine($"[1. Dijkstra con restricciones]");
        Console.WriteLine($"  Max 2 aristas (1 parada intermedia): costo = {costWith1Stop} (0 -> 2 -> 3)");
        Console.WriteLine($"  Max 3 aristas (2 paradas intermedias): costo = {costWith2Stops} (0 -> 1 -> 2 -> 3)");
        Console.WriteLine();
    }
}
