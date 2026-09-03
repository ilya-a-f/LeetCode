public class Solution
{
    public long CountRatioSubarrays(int[] nums, int a, int b)
    {
        var result = 0L;
        var n = nums.Length;
        var prefix = new long[n + 1];

        for (var i = 0; i < n; i++)
        {
            if (int.IsOddInteger(nums[i]))
                prefix[i + 1] = prefix[i] + a;

            if (int.IsEvenInteger(nums[i]))
                prefix[i + 1] = prefix[i] - b;
        }

        var sorted = prefix.Order().ToArray();
        var tree = new FenwickTree(prefix.Length);

        foreach (var sum in prefix)
        {
            var index = sorted.BinarySearch(sum);
            result += tree.Query(index);
            tree.Update(index, +1);
        }

        return result;
    }
}

public class FenwickTree
{
    int[] treeArray;

    public FenwickTree(int size)
    {
        this.treeArray = new int[size + 1];
    }

    public void Update(int index, int delta)
    {
        for (var i = ++index; i < treeArray.Length; i += i & -i)
            treeArray[i] += delta;
    }

    public int Query(int index)
    {
        var sum = 0;

        for (var i = ++index; i > 0; i -= i & -i)
            sum += treeArray[i];

        return sum;
    }
}