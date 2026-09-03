public class Solution
{
    public int CountRatioSubarrays(int[] nums, int a, int b)
    {
        var result = 0;
        var n = nums.Length;
        var even = new int[n + 1];
        var odd  = new int[n + 1];

        for (var i = 0; i < n; i++)
        {
            even[i + 1] = even[i] + (int.IsEvenInteger(nums[i]) ? 1 : 0);
            odd [i + 1] = odd [i] + (int.IsOddInteger (nums[i]) ? 1 : 0);
        }

        for (var i = 0; i < n; i++)
        for (var j = i; j < n; j++)
        {
            var x = even[j + 1] - even[i];
            var y = odd [j + 1] - odd [i];

            if (y > 0 && x * b <= y * a)
                result += 1;
        }

        return result;
    }
}