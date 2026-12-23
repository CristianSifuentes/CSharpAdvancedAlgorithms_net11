using System.Numerics;

namespace CSharpAdvancedAlgorithms;

public static class BitmaskAssignment
{
    public static int MinAssignmentCost(int[,] cost)
    {
        int n = cost.GetLength(0);
        int states = 1 << n;
        const int inf = int.MaxValue / 4;

        var dp = new int[states];
        Array.Fill(dp, inf);
        dp[0] = 0;

        for (int mask = 0; mask < states; mask++)
        {
            int worker = BitOperations.PopCount((uint)mask);
            if (worker >= n || dp[mask] == inf)
                continue;

            for (int task = 0; task < n; task++)
            {
                if ((mask & (1 << task)) != 0)
                    continue;

                int nextMask = mask | (1 << task);
                int candidate = dp[mask] + cost[worker, task];
                if (candidate < dp[nextMask])
                    dp[nextMask] = candidate;
            }
        }

        return dp[states - 1];
    }

    public static void RunDemo()
    {
        int[,] cost =
        {
            { 9, 2, 7, 8 },
            { 6, 4, 3, 7 },
            { 5, 8, 1, 8 },
            { 7, 6, 9, 4 }
        };

        int minCost = MinAssignmentCost(cost);

        Console.WriteLine($"[5. Asignación de tareas con Bitmask DP]");
        Console.WriteLine($"  Costo mínimo total (N=4 trabajadores/tareas) = {minCost}");
        Console.WriteLine();
    }
}
