public class Solution
{
    public int MinimumIndex(IList<int> nums)
    {
        var (dominant, count) = FindDominant();
        var current = 0;
        var left = 0;
        var right = nums.Count;

        foreach (var (i, num) in nums.Index())
        {
            left += 1;
            right -= 1;
            current += num == dominant ? 1 : 0;

            if (IsValid(current, left) && IsValid(count - current, right))
                return i;
        }

        return -1;

        bool IsValid(int count, int length) => count > length / 2;

        (int dominant, int count) FindDominant()
        {
            var count = 0;
            var candidate = 0;

            foreach (var num in nums)
            {
                candidate = count == 0 ? num : candidate;
                count += candidate == num ? +1 : -1;
            }

            count = 0;
            foreach (var num in nums)
                count += num == candidate ? +1 : 0;
            
            return (candidate, count);
        }
    }
}