public class Solution
{
    public int SubarraysWithMoreOnesThanZeroes(int[] nums)
    {
        var (min, max) = GetBalanceMinMax(nums);
        var tree = new FenwickTree(max - min + 1);
        int result = 0, balance = 0, offset = -min;
        tree.Update(offset, +1);

        foreach (var num in nums)
        {
            balance += num == 1 ? +1 : -1;
            tree.Update(balance + offset, +1);

            var less = balance + offset - 1;
            result += tree.PrefixSum(less);
            result %= 1_000_000_007;
        }

        return result;
    }

    public (int Min, int Max) GetBalanceMinMax(int[] nums)
    {
        var balance = 0;
        var (min, max) = (0, 0);

        foreach (var num in nums)
        {
            balance += num == 1 ? +1 : -1;
            max = Math.Max(max, balance);
            min = Math.Min(min, balance);
        }

        return (min, max);
    }
}

public class FenwickTree
{
    int[] tree;

    public FenwickTree(int n)
    {
        this.tree = new int[n + 1];
    }

    public void Update(int index, int delta)
    {
        for (var i = ++index; i < tree.Length; i += i & -i)
            tree[i] += delta;
    }

    public int PrefixSum(int index)
    {
        var sum = 0;

        for (var i = ++index; i > 0; i -= i & -i)
            sum += tree[i];

        return sum;
    }
}