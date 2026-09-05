public class Solution
{
    public int CreateSortedArray(int[] instructions)
    {
        var result = 0;
        var maxValue = instructions.Max();
        var nums = new FenwickTree(maxValue);

        for (var i = 0; i < instructions.Length; i++)
        {
            var value = instructions[i];
            var costLess = nums.Query(value - 1);
            var costGreater = i - nums.Query(value);
            result += Math.Min(costLess, costGreater);
            result %= 1_000_000_007;
            nums.Insert(value);
        }

        return result;
    }
}

public class FenwickTree
{
    readonly int maxValue;

    readonly Dictionary<int, int> store = new();

    public FenwickTree(int maxValue) => this.maxValue = maxValue;

    public void Insert(int value)
    {
        for (value++; value <= maxValue + 1; value += value & -value)
            store[value] = store.GetValueOrDefault(value) + 1;
    }

    public int Query(int value)
    {
        var sum = 0;

        for (value++; value > 0; value -= value & -value)
            sum += store.GetValueOrDefault(value);

        return sum;
    }
}