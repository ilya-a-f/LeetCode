public class Solution
{
    public int TriangleNumber(int[] nums)
    {
        Array.Sort(nums);

        var result = 0;
        for (var i = 0; i < nums.Length; i++)
        for (var j = 1 + i; j < nums.Length; j++)
        {
            Predicate<int> predicate = k => nums[k] >= nums[i] + nums[j];
            result += BinarySearch(nums, j + 1, predicate) - j - 1;
        }

        return result;
    }

    public int BinarySearch(int[] nums, int start, Predicate<int> predicate)
    {
        var left = start;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}