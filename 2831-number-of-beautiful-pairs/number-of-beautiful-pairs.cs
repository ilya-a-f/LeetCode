public class Solution
{
    public int CountBeautifulPairs(int[] nums)
    {
        var result = 0;

        for (var i = 0; i < nums.Length - 1; i++)
        for (var j = i + 1; j < nums.Length; j++)
        {
            var n = (int)Math.Log10(nums[i]);
            var a = nums[i] / (int)Math.Pow(10, n) % 10;
            var b = nums[j] % 10;
            result += GCD(a, b) == 1 ? 1 : 0;
        }

        return result;

        int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);
    }
}