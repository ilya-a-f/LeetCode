public class Solution
{
    public int DistinctAverages(int[] nums)
    {
        Array.Sort(nums);

        var left = 0;
        var right = nums.Length - 1;
        var result = new HashSet<double>();

        while (left < right)
        {
            var min = nums[left];
            var max = nums[right];
            var avg = 0.5 * (max + min);
            left += 1;
            right -= 1;
            result.Add(avg);
        }

        return result.Count;
    }
}