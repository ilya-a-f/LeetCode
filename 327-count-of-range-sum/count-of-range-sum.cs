public class Solution
{
    public int CountRangeSum(int[] nums, int lower, int upper)
    {
        var n = nums.Length;
        var prefixSum = new long[n + 1];

        for (var i = 0; i < n; i++)
            prefixSum[i + 1] = nums[i] + prefixSum[i];

        var sums = prefixSum.Distinct().Order().ToList();

        var sum = 0L;
        var result = 0;
        var tree = new FenwickTree(sums.Count);
        tree.Update(sums.BinarySearch(sum), +1);

        for (var i = 0; i < n; i++)
        {
            sum += nums[i];

            var sumLower1 = sum - lower;
            var indexBs1 = sums.BinarySearch(sumLower1);
            var indexAbs1 = Math.Abs(indexBs1 + 1) - 1;
            var indexCount1 = tree.Query(indexAbs1);

            var sumUpper2 = sum - upper;
            var indexBs2 = sums.BinarySearch(sumUpper2);
            var indexAbs2 = indexBs2 < 0 ? ~indexBs2 : indexBs2;
            var indexCount2 = tree.Query(indexAbs2 - 1);

            result += indexCount1 - indexCount2;
            tree.Update(sums.BinarySearch(sum), +1);
        }

        return result;
    }
}

public class FenwickTree
{
    int size;
    int[] treeArray;

    public FenwickTree(int size)
    {
        this.size = size;
        this.treeArray = new int[size + 1];
    }

    public void Update(int index, int delta)
    {
        if (index < 0 || index >= size || delta == 0)
            return;

        for (var i = ++index; i < treeArray.Length; i += i & -i)
            treeArray[i] += delta;
    }

    public int Query(int index)
    {
        var sum = 0;

        // if (index < 0)
        //     throw new Exception($"index={index} > 0");

        // if (index >= size)
        //     throw new Exception($"index={index} >= size ({size})");

        for (var i = ++index; i > 0; i -= i & -i)
            sum += treeArray[i];

        return sum;
    }
}