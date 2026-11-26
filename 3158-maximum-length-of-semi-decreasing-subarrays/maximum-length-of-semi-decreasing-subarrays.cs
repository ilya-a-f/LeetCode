public class Solution
{
    public int MaxSubarrayLength(int[] nums)
    {
        var result = 0;
        var values = new List<int>();
        var indices = new List<int>();

        for (var i = 0; i < nums.Length; i++)
        {
            var index = values.BinarySearch(nums[i]);
            var j = Math.Abs(index + 1);

            if (j != values.Count)
            {
                var length = i - indices[j] + 1;
                result = Math.Max(result, length);
            }
            
            if (values.Count == 0 || values[^1] < nums[i])
            {
                values.Add(nums[i]);
                indices.Add(i);
            }
        }

        return result;
    }
}