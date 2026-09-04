public class Solution
{
    public long NumberOfPairs(int[] nums1, int[] nums2, int diff)
    {
        var n = nums1.Length;
        var nums = new int[n];

        for (var i = 0; i < n; i++)
            nums[i] = nums1[i] - nums2[i];

        var result = 0L;
        var tree = new FenwickTree(n);
        var rank = nums.Order().ToArray();

        foreach (var num in nums)
        {
            var queryIndex = rank.BinarySearch(num + diff);
            var upperBound = Math.Abs(queryIndex + 1);
            result += tree.Query(upperBound - 1);

            var updateIndex = rank.BinarySearch(num);
            tree.Update(updateIndex, +1);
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