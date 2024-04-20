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
            var avg = (nums[left++] + nums[right--]) / 2d;
            result.Add(avg);
        }

        return result.Count;
    }
}