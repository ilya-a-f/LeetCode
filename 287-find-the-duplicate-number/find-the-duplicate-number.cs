public class Solution
{
    public int FindDuplicate(int[] nums)
    {
        var left = 1;
        var right = nums.Length - 1;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var count = nums.Count(num => num <= mid);

            if (count <= mid)
            {
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }

        return left;
    }
}