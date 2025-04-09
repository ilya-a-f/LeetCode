public class Solution
{
    public int MissingElement(int[] nums, int k)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (Missed(mid) < k)
                left = mid + 1;
            else
                right = mid;
        }

        var missed = Missed(left - 1);
        var need = k - missed;
        return nums[left - 1] + need;

        int Missed(int i) => nums[i] - nums[0] - i;
    }
}