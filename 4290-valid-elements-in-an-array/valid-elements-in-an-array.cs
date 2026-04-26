public class Solution
{
    public IList<int> FindValidElements(int[] nums)
    {
        var n = nums.Length;
        var left = int.MinValue;
        var right = int.MinValue;
        var isValid = new BitArray(n);

        for (var i = 0; i < n; i++)
        {
            var j = n - i - 1;
            isValid[i] |= nums[i] > left;
            isValid[j] |= nums[j] > right;
            left = Math.Max(left, nums[i]);
            right = Math.Max(right, nums[j]);
        }

        var result = new List<int>();
        isValid[0] = isValid[n - 1] = true;

        for (var i = 0; i < n; i++)
        {
            if (isValid[i])
                result.Add(nums[i]);
        }

        return result;
    }
}