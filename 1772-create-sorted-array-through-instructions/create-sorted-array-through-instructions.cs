public class Solution
{
    public int CreateSortedArray(int[] instructions)
    {
        var result = 0;
        var n = instructions.Length;
        var nums = new SortedSet<int>();
        var maxValue = instructions.Max();
        var tree = new FenwickTree(maxValue);

        for (var i = 0; i < n; i++)
        {
            var instruction = instructions[i];
            var cost1 = tree.Query(instruction - 1);
            var cost2 = i - tree.Query(instruction);
            result += Math.Min(cost1, cost2);
            result %= 1_000_000_007;
            
            // Console.WriteLine($"i={i} inst={instruction} nums={string.Join(',', nums)} cost1={cost1} cost2={cost2} minCost={Math.Min(cost1, cost2)} result={result}");
        
            tree.Insert(instruction);
            nums.Add(instruction);
        }

        return result;
    }
}

public class FenwickTree
{
    int maxValue;
    Dictionary<int, int> tree = new();

    public FenwickTree(int maxValue) => this.maxValue = maxValue + 1;

    public void Insert(int value)
    {
        for (value++; value <= maxValue; value += value & -value)
            tree[value] = tree.GetValueOrDefault(value) + 1;
    }

    public int Query(int value)
    {
        var sum = 0;

        for (value++; value > 0; value -= value & -value)
            sum += tree.GetValueOrDefault(value);

        return sum;
    }
}