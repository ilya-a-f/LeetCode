public class Solution
{
    public int CountBeautifulPairs(int[] nums)
    {
        var pair = 0;

        int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);

        for (var i = 0; i < nums.Length - 1; i++)
        {
            var n = (int)Math.Log10(nums[i]);
            var m = (int)Math.Pow(10, n);
            var a = nums[i] / m % 10;

            for (var j = i + 1; j < nums.Length; j++)
            {
                var b = nums[j] % 10;
                pair += GCD(a, b) == 1 ? 1 : 0;
            }
        }

        return pair;
    }
}