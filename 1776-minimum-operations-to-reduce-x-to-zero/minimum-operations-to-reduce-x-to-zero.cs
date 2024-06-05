public class Solution
{
    public int MinOperations(int[] nums, int x)
    {
        var sum = 0L;
        var prefix = Array.ConvertAll(nums, num => sum += num);

        var result = int.MaxValue;
        var subsum = prefix[^1] - x;
        if (subsum == 0)
            return nums.Length;

        for (var i = 0; i < nums.Length; i++)
        {
            var target = subsum + prefix.ElementAtOrDefault(i - 1);
            var j = Array.BinarySearch(prefix, i, nums.Length - i, target);

            if (j >= 0)
            {
                var len = j - i + 1;
                var ops = nums.Length - len;
                result = Math.Min(result, ops);
            }
        }

        return result == int.MaxValue ? -1 : result;
    }
}