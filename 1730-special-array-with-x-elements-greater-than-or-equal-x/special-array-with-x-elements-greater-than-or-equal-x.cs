public class Solution
{
    public int SpecialArray(int[] nums)
    {
        var left = 0;
        var right = nums.Length;

        while (left <= right)
        {
            var count = 0;
            var mid = (left + right) / 2;

            foreach (var num in nums)
                if (num >= mid)
                    count += 1;

            if (count < mid)
                right = mid - 1;

            if (count > mid)
                left = mid + 1;

            if (count == mid)
                return count;
        }

        return -1;
    }
}