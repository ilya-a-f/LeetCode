public class Solution
{
    public int SubarraysWithMoreOnesThanZeroes(int[] nums)
    {
        var (minBalance, maxBalance) = ComputeBalanceRange(nums);
        var freqTree = new FenwickTree(maxBalance - minBalance + 1);
        int result = 0, balance = 0, balanceOffset = -minBalance;
        freqTree.Update(balanceOffset, +1);

        foreach (var num in nums)
        {
            balance += num == 1 ? +1 : -1;
            freqTree.Update(balance + balanceOffset, +1);

            var strictlyLessValue = balance + balanceOffset - 1;
            result += freqTree.PrefixSum(strictlyLessValue);
            result %= 1_000_000_007;
        }

        return result;
    }

    public (int MinBalance, int MaxBalance) ComputeBalanceRange(int[] nums)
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
    int[] treeArray;

    public FenwickTree(int n)
    {
        this.treeArray = new int[n + 1];
    }

    public void Update(int val, int delta)
    {
        for (var i = ++val; i < treeArray.Length; i += i & -i)
            treeArray[i] += delta;
    }

    public int PrefixSum(int val)
    {
        var sum = 0;

        for (var i = ++val; i > 0; i -= i & -i)
            sum += treeArray[i];

        return sum;
    }
}