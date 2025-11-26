public class Solution
{
    public int MinimumDistance(int[] nums)
    {
        var result = int.MaxValue;
        var dictBeg = new Dictionary<int, int>();
        var dictMid = new Dictionary<int, int>();

        for (var end = 0; end < nums.Length; end++)
        {
            var num = nums[end];

            if (dictBeg.TryGetValue(num, out var beg))
                result = Math.Min(result, 2 * (end - beg));

            if (dictMid.TryGetValue(num, out var mid))
                dictBeg[num] = mid;

            dictMid[num] = end;
        }

        return result == int.MaxValue ? -1 : result;
    }
}