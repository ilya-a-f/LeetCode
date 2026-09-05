using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int CreateSortedArray(int[] instructions)
    {
        var result = 0;
        var maxValue = instructions.Max();
        var tree = new FenwickTree(maxValue);

        for (var i = 0; i < instructions.Length; i++)
        {
            var value = instructions[i];
            var cost1 = tree.Query(value - 1);
            var cost2 = i - tree.Query(value);
            result += Math.Min(cost1, cost2);
            result %= 1_000_000_007;
            tree.Insert(value);
        }

        return result;
    }
}

public class FenwickTree
{
    readonly int maxValue;

    readonly Dictionary<int, int> tree = new();

    public FenwickTree(int maxValue) => this.maxValue = maxValue;

    public void Insert(int value)
    {
        for (value++; value <= maxValue + 1; value += value & -value)
        {
            ref var count = ref GetValueRefOrAddDefault(tree, value, out _);
            count++;
        }
    }

    public int Query(int value)
    {
        var sum = 0;

        for (value++; value > 0; value -= value & -value)
            sum += tree.GetValueOrDefault(value);

        return sum;
    }
}