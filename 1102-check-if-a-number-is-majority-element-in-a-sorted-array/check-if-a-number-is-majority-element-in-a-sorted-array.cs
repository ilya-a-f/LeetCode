public class Solution
{
    public bool IsMajorityElement(int[] nums, int target)
    {
        var to = FindIndex(nums, cur => cur > target);
        var from = FindIndex(nums, cur => cur >= target);
        return to - from > nums.Length / 2;
    }

    public int FindIndex(int[] arr, Predicate<int> predicate)
    {
        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var cur = arr[mid];
            if (predicate(cur))
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left;
    }
}