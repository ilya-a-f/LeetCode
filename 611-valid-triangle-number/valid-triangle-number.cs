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
            var index = BinarySearch(nums, predicate);
            result += Math.Max(index, j + 1) - j - 1;
        }

        return result;
    }

    public int BinarySearch(int[] nums, Predicate<int> predicate)
    {
        var left = 0;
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