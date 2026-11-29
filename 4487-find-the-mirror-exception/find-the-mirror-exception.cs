public class Solution
{
    public int FindMirrorException(int[] nums)
    {
        Array.Sort(nums);

        foreach (var num in nums)
        {
            var reverse = 0;

            for (var tmp = num; tmp > 0; tmp /= 10)
                reverse = reverse * 10 + tmp % 10;

            if (nums.BinarySearch(reverse) < 0)
                return num;
        }

        return -1;
    }
}