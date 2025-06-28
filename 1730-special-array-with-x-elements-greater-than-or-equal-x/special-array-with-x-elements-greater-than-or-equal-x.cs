public class Solution
{
    public int SpecialArray(int[] nums)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CheckNumber(mid) > mid)
                left = mid + 1;
            else
                right = mid;
        }

        return CheckNumber(left) == left ? left : -1;

        int CheckNumber(int k)
        {
            var count = 0;

            foreach (var num in nums)
                if (num >= k)
                    count += 1;

            return count;
        }
    }
}