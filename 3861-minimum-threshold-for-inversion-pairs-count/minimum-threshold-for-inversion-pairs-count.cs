public class Solution
{
    public int MinThreshold(int[] nums, int k)
    {
        var n = nums.Length;
        var max = nums.Max();
        var (left, right) = (0, max);
        var tree = new FenwickTree(n);
        var rank = nums.Order().ToArray();

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var count = CountPairs(mid);

            if (count >= k)
                right = mid;
            else
                left = mid + 1;
        }

        return left != max ? left : -1;

        int CountPairs(int x)
        {
            tree.Clear();
            var result = 0;

            foreach (var num in nums)
            {
                // count seen sums less or equal (sum - lower)
                var lowerIndex = rank.BinarySearch(num + 1);
                var lowerValue = Math.Max(lowerIndex, ~lowerIndex) - 1;
                var lowerCount = tree.Query(lowerValue);

                // count seen sums less than (sum - upper)
                var upperIndex = rank.BinarySearch(num + x);
                var upperValue = Math.Max(upperIndex, ~upperIndex - 1);
                var upperCount = tree.Query(upperValue);

                tree.Update(rank.BinarySearch(num), +1);
                result += upperCount - lowerCount;
            }

            return result;
        }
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

    public void Clear() => Array.Clear(treeArray);
}