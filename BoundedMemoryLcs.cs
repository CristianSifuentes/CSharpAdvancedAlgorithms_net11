using System.Buffers;

namespace CSharpAdvancedAlgorithms;

public static class BoundedMemoryLcs
{
    public static int ComputeLcsLength(ReadOnlySpan<char> a, ReadOnlySpan<char> b)
    {
        if (b.Length > a.Length)
            (a, b) = (b, a);

        int m = b.Length;
        int[] prev = ArrayPool<int>.Shared.Rent(m + 1);
        int[] curr = ArrayPool<int>.Shared.Rent(m + 1);

        try
        {
            Array.Clear(prev, 0, m + 1);
            Array.Clear(curr, 0, m + 1);

            for (int i = 1; i <= a.Length; i++)
            {
                char ca = a[i - 1];
                for (int j = 1; j <= m; j++)
                {
                    if (ca == b[j - 1])
                        curr[j] = prev[j - 1] + 1;
                    else
                        curr[j] = Math.Max(prev[j], curr[j - 1]);
                }

                (prev, curr) = (curr, prev);
            }

            return prev[m];
        }
        finally
        {
            ArrayPool<int>.Shared.Return(prev);
            ArrayPool<int>.Shared.Return(curr);
        }
    }

    public static void RunDemo()
    {
        const string s1 = "CEBOLLITAS_FC_ONNX_DOTNET11";
        const string s2 = "CEBOLLITAS_ONNX_RUNTIME_11";
        int length = ComputeLcsLength(s1, s2);

        Console.WriteLine($"[2. LCS con memoria acotada O(min(n,m)) + ArrayPool<int>]");
        Console.WriteLine($"  s1 = {s1}");
        Console.WriteLine($"  s2 = {s2}");
        Console.WriteLine($"  LCS length = {length}");
        Console.WriteLine();
    }
}
