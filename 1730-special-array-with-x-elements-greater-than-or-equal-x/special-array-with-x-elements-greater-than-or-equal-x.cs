public class Solution
{
    public int SpecialArray(int[] nums)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var count = CountGreaterOrEqual(mid);

            if (count == mid)
                return count;

            if (count > mid)
                left = mid + 1;
            else
                right = mid;
        }

        return CountGreaterOrEqual(left) == left ? left : -1;

        int CountGreaterOrEqual(int k)
        {
            var n = 0;

            foreach (var num in nums)
                if (num >= k)
                    n += 1;

            return n;
        }
    }
}