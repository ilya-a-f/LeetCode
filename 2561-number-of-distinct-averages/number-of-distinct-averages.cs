public class Solution
{
    public int DistinctAverages(int[] nums)
    {
        Array.Sort(nums);

        var left = 0;
        var right = nums.Length - 1;
        var result = new HashSet<double>();

        while (left < right)
            result.Add(0.5d * (nums[left++] + nums[right--]));

        return result.Count;
    }
}