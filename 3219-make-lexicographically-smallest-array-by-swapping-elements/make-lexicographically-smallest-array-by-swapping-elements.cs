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
            if (end == nums.Length || nums[end] - nums[end - 1] > limit)
            {
                var span = indices.AsSpan(start..end);
                span.Sort();

                for (var i = 0; i < span.Length; i++)
                    result[span[i]] = nums[start + i];

                start = end;
            } 
        }

        return result;
    }
}