public class Solution
{
    public int MinThreshold(int[] nums, int k)
    {
        var max = int.MaxValue;
        var left = 0;
        var right = max;
        var rank = nums.ToArray();
        Array.Sort(rank);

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
            var count = 0;
            var tree = new FenwickTree(nums.Length);

            foreach (var num in nums)
            {
                // count seen nums less or equal num + x
                var upperIndex = rank.BinarySearch(num + x);
                var upperValue = Math.Max(upperIndex, ~upperIndex - 1);
                var upperCount = tree.Query(upperValue);

                // count seen nums less or equal num
                var lowerIndex = rank.BinarySearch(num);
                var lowerValue = Math.Max(lowerIndex, ~lowerIndex - 1);
                var lowerCount = tree.Query(lowerValue);

                count += upperCount - lowerCount;
                tree.Update(lowerIndex, +1);
            }

            return count;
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
}