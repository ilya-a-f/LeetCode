public class Solution
{
    public int MaxIncreasingSubarrays(IList<int> nums)
    {
        var len = 0;
        var prev = int.MinValue;
        var lens = nums.Select(num => len = prev < (prev = num) ? len + 1 : 1).ToArray();

        var left = 1;
        var right = nums.Count / 2;

        while (left <= right)
        {
            var k = left + (right - left) / 2;
            var check = lens.Skip(k).Zip(lens).Any(p => p.First >= k && p.Second >= k);
            
            if (check)
                left = k + 1;
            else
                right = k - 1;
        }

        return right;
    }
}