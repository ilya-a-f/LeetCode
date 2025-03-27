public class Solution
{
    public int MinimumIndex(IList<int> nums)
    {
        var (dominant, count) = FindDominant(nums);
        var left = new SubArray(dominant, Count: 0, Length: 0);
        var right = new SubArray(dominant, count, nums.Count);

        foreach (var num in nums)
        {
            if (left.Add(num) && right.Remove(num))
                return left.Length - 1;
        }

        return -1;
    }

    record struct SubArray(int Dominant, int Count, int Length)
    {
        public bool Add(int num)
        {
            Length += 1;
            if (num == Dominant)
                Count += 1;
            
            return Count > Length / 2;
        }

        public bool Remove(int num)
        {
            Length -= 1;
            if (num == Dominant)
                Count -= 1;
            
            return Count > Length / 2;
        }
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