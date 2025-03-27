public class Solution
{
    public int MinimumIndex(IList<int> nums)
    {
        var (dominant, count) = FindDominant();

        var left = 0;
        var right = count;

        for (var i = 0; i < nums.Count; i++)
        {
            if (nums[i] == dominant)
            {
                left += 1;
                right -= 1;
            
                if (left > (i + 1) / 2 &&
                    right > (nums.Count - i - 1) / 2)
                    return i;
            }
        }

        return -1;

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