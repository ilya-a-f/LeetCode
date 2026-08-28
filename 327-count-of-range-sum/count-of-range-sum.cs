public class Solution
{
    public int CountRangeSum(int[] nums, int lower, int upper)
    {
        var n = nums.Length;
        var sums = new long[n + 1];

        for (var i = 0; i < n; i++)
            sums[i + 1] = sums[i] + nums[i];

        Array.Sort(sums);

        var sum = 0L;
        var result = 0;
        var tree = new FenwickTree(sums.Length);
        tree.Update(sums.BinarySearch(sum), +1);

        for (var i = 0; i < n; i++)
        {
            sum += nums[i];

            // count seen sums less or equal (sum - lower)
            var indexLower = sums.BinarySearch(sum - lower);
            var valueLower = Math.Max(indexLower, ~indexLower - 1);
            var countLower = tree.Query(valueLower);

            // count seen sums less than (sum - upper)
            var indexUpper = sums.BinarySearch(sum - upper);
            var valueUpper = Math.Max(indexUpper, ~indexUpper) - 1;
            var countUpper = tree.Query(valueUpper);

            tree.Update(sums.BinarySearch(sum), +1);
            result += countLower - countUpper;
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