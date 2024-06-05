public class Solution
{
    public int MinOperations(int[] nums, int x)
    {
        var sum = 0L;
        var prefix = Array.ConvertAll(nums, num => sum += num);

        if (prefix[^1] == x)
            return nums.Length;

        var result = int.MaxValue;

        for (var i = 0; i < nums.Length; i++)
        {
            var target = prefix[^1] - x + prefix.ElementAtOrDefault(i - 1);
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