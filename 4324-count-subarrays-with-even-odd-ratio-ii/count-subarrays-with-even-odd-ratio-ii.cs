public class Solution
{
    public long CountRatioSubarrays(int[] nums, int a, int b)
    {
        var result = 0L;
        var n = nums.Length;
        var prefix = new long[n + 1];
        var tree = new FenwickTree(prefix.Length);
        
        for (var i = 0; i < n; i++)
        {
            prefix[i + 1] = prefix[i];
            prefix[i + 1] += nums[i] % 2 == 0 ? -b : +a;
        }

        var sum = 0L;
        Array.Sort(prefix);
        tree.Update(prefix.BinarySearch(0L), +1);

        foreach (var num in nums)
        {
            sum += int.IsEvenInteger(num) ? -b : +a;
            var index = prefix.BinarySearch(sum);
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