public class Solution
{
    record struct SubArray(int Dominant, int Count, int Length)
    {
        public bool Add(int num) =>
            (Count += num == Dominant ? 1 : 0) > ++Length / 2;

        public bool Remove(int num) =>
            (Count -= num == Dominant ? 1 : 0) > --Length / 2;
    }

    public int MinimumIndex(IList<int> nums)
    {
        var (dominant, count) = FindDominant(nums);
        var left = new SubArray(dominant, Count: 0, Length: 0);
        var right = new SubArray(dominant, count, Length: nums.Count);

        foreach (var num in nums)
        {
            if (left.Add(num) && right.Remove(num))
                return left.Length - 1;
        }

        return -1;
    }

    public (int dominant, int total) FindDominant(IList<int> nums)
    {
        var major = 0;
        var count = 0;
        var total = 0;

        foreach (var num in nums)
        {
            major = count == 0 ? num : major;
            count += major == num ? +1 : -1;
        }

        foreach (var num in nums)
        {
            total += num == major ? 1 : 0;
        }

        return (major, total);
    }
}