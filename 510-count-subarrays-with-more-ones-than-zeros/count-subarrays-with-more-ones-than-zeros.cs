public class Solution
{
    public int SubarraysWithMoreOnesThanZeroes(int[] nums)
    {
        var diff = 0;
        var result = 0;
        var (min, max) = GetMinMax();
        var offset = Math.Abs(min);
        var tree = new FenwickTree(max - min);

        tree.Increase(offset);

        foreach (var num in nums)
        {
            diff += num == 1 ? 1 : -1;
            tree.Increase(diff + offset);

            var index = diff + offset - 1;
            result += tree.PrefixSum(index);
            result %= 1_000_000_007;
        }

        return result;

        (int Min, int Max) GetMinMax()
        {
            var diff = 0;
            var (min, max) = (0, 0);

            foreach (var num in nums)
            {
                diff += num == 1 ? 1 : -1;
                max = Math.Max(max, diff);
                min = Math.Min(min, diff);
            }

            return (min, max);
        }
    }
}

public class FenwickTree
{
    int[] tree;

    public FenwickTree(int n)
    {
        this.tree = new int[n + 1];
    }

    public void Increase(int index)
    {
        for (var i = ++index; i < tree.Length; i += i & -i)
            tree[i]++;
    }

    public int PrefixSum(int index)
    {
        var sum = 0;

        for (var i = ++index; i > 0; i -= i & -i)
            sum += tree[i];

        return sum;
    }
}