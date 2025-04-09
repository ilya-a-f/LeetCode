public class Solution
{
    public int MissingElement(int[] nums, int k)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (MissingCount(mid) < k)
                left = mid + 1;
            else
                right = mid;
        }

        var i = left - 1;
        var need = k - MissingCount(i);
        return nums[i] + need;

        int MissingCount(int i) => nums[i] - nums[0] - i;
    }
}