public class Solution
{
    public long CountRatioSubarrays(int[] nums, int a, int b)
    {
        var result = 0L;
        var n = nums.Length;
        var tree = new FenwickTree(n + 1);
        Span<long> prefix = stackalloc long[n + 1];
        Span<long> sorted = stackalloc long[n + 1];

        for (int i = 0, x = 0, y = 0; i < n; i++)
        {
            x += int.IsEvenInteger(nums[i]) ? 1 : 0;
            y += int.IsOddInteger (nums[i]) ? 1 : 0;
            prefix[i + 1] = 1L * a * y - 1L * b * x;
            sorted[i + 1] = 1L * a * y - 1L * b * x;
        }

        sorted.Sort();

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