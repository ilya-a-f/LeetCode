public class Solution
{
    public long CountRatioSubarrays(int[] nums, int a, int b)
    {
        var prefix = new long[nums.Length + 1];

        for (long i = 0, sum = 0; i < nums.Length; i++)
        {
            var isOdd = nums[i] % 2 != 0;
            var delta = isOdd ? +a : -b;
            prefix[i + 1] = prefix[i] + delta;
        }

        var result = 0L;
        var tree = new FenwickTree(prefix.Length);

        Array.Sort(prefix);
        tree.Update(prefix.BinarySearch(0L), +1);

        for (long i = 0, sum = 0; i < nums.Length; i++)
        {
            sum += int.IsOddInteger(nums[i]) ? +a : -b;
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