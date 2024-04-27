public class Solution
{
    public int SpecialArray(int[] nums)
    {
        Array.Sort(nums);

        var x = BinarySearch(0, nums.Length, x =>
            nums.Count(num => num >= x) <= x);

        return nums[^x] >= x ? x : -1;
    }

    public int BinarySearch(int left, int right, Predicate<int> predicate)
    {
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