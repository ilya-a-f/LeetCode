public class Solution
{
    public long NumberOfPairs(int[] nums1, int[] nums2, int diff)
    {
        var result = 0L;
        var n = nums1.Length;
        var ranks = new int[n];
        var tree = new FenwickTree(n);

        for (var i = 0; i < n; i++)
            ranks[i] = nums1[i] - nums2[i];
        
        Array.Sort(ranks);

        for (var j = 0; j < n; j++)
        {
            var target = nums1[j] - nums2[j] + diff;
            var index = ranks.BinarySearch(target);
            var value = Math.Abs(index + 1) - 1;
            var count = tree.Query(value);

            var updateIndex = ranks.BinarySearch(nums1[j] - nums2[j]);
            tree.Update(updateIndex, +1);
            result += count;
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