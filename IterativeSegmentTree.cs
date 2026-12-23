namespace CSharpAdvancedAlgorithms;

public sealed class IterativeSegmentTree
{
    private readonly int _n;
    private readonly long[] _tree;

    public IterativeSegmentTree(ReadOnlySpan<long> values)
    {
        _n = values.Length;
        _tree = new long[_n * 2];

        for (int i = 0; i < _n; i++)
            _tree[_n + i] = values[i];

        for (int i = _n - 1; i > 0; i--)
            _tree[i] = _tree[i << 1] + _tree[i << 1 | 1];
    }

    public void Update(int index, long newValue)
    {
        int pos = index + _n;
        _tree[pos] = newValue;

        for (pos >>= 1; pos >= 1; pos >>= 1)
            _tree[pos] = _tree[pos << 1] + _tree[pos << 1 | 1];
    }

    public long QuerySum(int leftInclusive, int rightExclusive)
    {
        long sum = 0;
        for (int l = leftInclusive + _n, r = rightExclusive + _n; l < r; l >>= 1, r >>= 1)
        {
            if ((l & 1) == 1) sum += _tree[l++];
            if ((r & 1) == 1) sum += _tree[--r];
        }
        return sum;
    }

    public static void RunDemo()
    {
        long[] data = [2, 5, 1, 4, 9, 3];
        var seg = new IterativeSegmentTree(data);
        long before = seg.QuerySum(1, 5); // 5 + 1 + 4 + 9 = 19
        seg.Update(2, 10);                // 1 -> 10
        long after = seg.QuerySum(1, 5);  // 5 + 10 + 4 + 9 = 28

        Console.WriteLine($"[4. Segment Tree iterativo (arreglo plano)]");
        Console.WriteLine($"  Suma rango [1, 5) antes de update = {before}");
        Console.WriteLine($"  Suma rango [1, 5) después de update(2 -> 10) = {after}");
        Console.WriteLine();
    }
}
