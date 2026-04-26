public class Solution
{
    public IList<int> FindValidElements(int[] nums)
    {
        var cnt = nums.Length;
        var left = int.MinValue;
        var right = int.MinValue;
        var result = new List<int>();
        var isValid = new BitArray(cnt);

        isValid[0] = true;
        isValid[^1] = true;

        for (var i = 0; i < cnt; i++)
        {
            var j = cnt - i - 1;
            isValid[i] |= nums[i] > left;
            isValid[j] |= nums[j] > right;
            left = Math.Max(left, nums[i]);
            right = Math.Max(right, nums[j]);
        }

        for (var i = 0; i < cnt; i++)
        {
            if (isValid[i])
                result.Add(nums[i]);
        }

        return result;
    }
}