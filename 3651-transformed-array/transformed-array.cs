public class Solution
{
    public int[] ConstructTransformedArray(int[] nums)
    {
        var n = nums.Length;
        var result = new int[n];

        for (var i = 0; i < n; i++)
        {
            var j = i + nums[i];
            j = (j % n + n) % n;
            result[i] = nums[j];
        }

        return result;        
    }
}