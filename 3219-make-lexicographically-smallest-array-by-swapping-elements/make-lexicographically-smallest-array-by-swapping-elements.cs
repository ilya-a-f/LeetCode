public class Solution
{
    public int[] LexicographicallySmallestArray(int[] nums, int limit)
    {
        var n = nums.Length;
        var result = new int[n];
        var indices = new int[n];

        for (var i = 0; i < n; i++)
            indices[i] = i;

        Array.Sort(nums, indices);

        for (int start = 0, end = 1; end <= n; end++)
        {
            if (end == n || nums[end] - nums[end - 1] > limit)
            {
                var length = end - start;
                Array.Sort(indices, start, length);

                for (var i = 0; i < length; i++)
                {
                    var index = indices[start + i];
                    result[index] = nums[start + i];
                }

                start = end;
            } 
        }

        return result;
    }
}