namespace CSharpAdvancedAlgorithms;

public static class ZeroAllocStrings
{
    public static ReadOnlySpan<char> MinimumWindowSubstring(ReadOnlySpan<char> text, ReadOnlySpan<char> required)
    {
        if (text.IsEmpty || required.IsEmpty || required.Length > text.Length)
            return ReadOnlySpan<char>.Empty;

        Span<int> need = stackalloc int[128];
        int remaining = required.Length;

        foreach (char ch in required)
            need[ch]++;

        int left = 0, bestStart = 0, bestLen = int.MaxValue;

        for (int right = 0; right < text.Length; right++)
        {
            char cr = text[right];
            if (need[cr] > 0)
                remaining--;
            need[cr]--;

            while (remaining == 0)
            {
                int windowLen = right - left + 1;
                if (windowLen < bestLen)
                {
                    bestLen = windowLen;
                    bestStart = left;
                }

                char cl = text[left];
                need[cl]++;
                if (need[cl] > 0)
                    remaining++;
                left++;
            }
        }

        return bestLen == int.MaxValue ? ReadOnlySpan<char>.Empty : text.Slice(bestStart, bestLen);
    }

    public static void RunDemo()
    {
        ReadOnlySpan<char> text = "ADOBECODEBANC";
        ReadOnlySpan<char> pattern = "ABC";
        ReadOnlySpan<char> window = MinimumWindowSubstring(text, pattern);

        Console.WriteLine($"[3. Ventana deslizante sin asignaciones (ReadOnlySpan<char> + stackalloc)]");
        Console.WriteLine($"  Texto = {text}, Requerido = {pattern}");
        Console.WriteLine($"  Subcadena mínima = {window}");
        Console.WriteLine();
    }
}
