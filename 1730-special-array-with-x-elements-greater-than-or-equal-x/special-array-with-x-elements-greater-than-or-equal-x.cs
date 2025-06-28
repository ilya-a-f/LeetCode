public class Solution
{
    public int SpecialArray(int[] nums)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (mid >= CountGreaterOrEqual(mid))
                right = mid;
            else
                left = mid + 1;                
        }

        return CountGreaterOrEqual(left) == left ? left : -1;

        int CountGreaterOrEqual(int k)
        {
            var count = 0;

            foreach (var num in nums)
                if (num >= k)
                    count += 1;

            return count;
        }
    }
}