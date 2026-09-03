public class Solution
{
    public int MinThreshold(int[] nums, int k)
    {
        var rank = nums.ToArray();
        Array.Sort(rank);

        var max = int.MaxValue;
        var (left, right) = (0, max);

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CountPairs(mid, k))
                right = mid;
            else
                left = mid + 1;
        }

        return left != max ? left : -1;

        bool CountPairs(int x, int k)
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

                tree.Update(lowerIndex, +1);
                count += upperCount - lowerCount;
                if (count >= k)
                    return true;
            }

            return false;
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