public class Solution
{
    public int MinimumIndex(IList<int> nums)
    {
        var candidate = 0;
        var count = 0;

        foreach (var num in nums)
        {
            candidate = count == 0 ? num : candidate;           
            count += candidate == num ? +1 : -1;
        }

        count = 0;
        var total = nums.Count(num => num == candidate);

        for (var i = 0; i < nums.Count; i++)
        {
            if (nums[i] == candidate)
            {
                count += 1;
                total -= 1;
            }            
            
            if (IsDominant(count, i + 1) && IsDominant(total, nums.Count - i - 1))
                return i;
        }

        return -1;

        bool IsDominant(int count, int length) => count > length / 2;
    }
}