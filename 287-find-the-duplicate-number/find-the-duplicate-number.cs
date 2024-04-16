public class Solution
{
    public int FindDuplicate(int[] nums)
    {
        var left = 1;
        var right = nums.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            var count = nums.Count(num => num <= mid);

            if (count > mid)
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;
    }
}