public class Solution
{
    public int CountMajoritySubarrays(int[] nums, int target)
    {
        var result = 0;
        var counter = 0;
        var n = nums.Length;

        for (var i = 0; i < n; i++)
        for (var j = i; j < n; j++)
        {
            if (i == j)
                counter = 0;

            if (nums[j] == target)
                counter++;

            if (counter * 2 > j - i + 1)
                result++;
        }

        return result;
    }
}