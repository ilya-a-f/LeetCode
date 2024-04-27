public class Solution
{
    public int SpecialArray(int[] nums)
    {
        Array.Sort(nums);

        var result = BinarySearch(0, nums.Length, x =>
        {
            var index = BinarySearch(0, nums.Length, i => nums[i] >= x);
            return nums.Length - index <= x;
        });

        return nums[^result] >= result ? result : -1;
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