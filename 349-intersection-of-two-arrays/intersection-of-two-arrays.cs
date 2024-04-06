public class Solution
{
    public int[] Intersection(int[] nums1, int[] nums2)
    {
        Array.Sort(nums1);
        Array.Sort(nums2);

        var prev = int.MinValue;
        var result = new List<int>();

        foreach (var num in nums1)
        {
            if (prev != (prev = num) && BinarySearch(nums2, num))
            {
                result.Add(num);
            }
        }

        return result.ToArray();
    }

    public bool BinarySearch(int[] nums, int num)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] < num)
            {
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }

        return left < nums.Length && nums[left] == num;
    }
}