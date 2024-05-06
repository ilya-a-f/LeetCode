public class Solution
{
    public int CountBeautifulPairs(int[] nums)
    {
        var result = 0;

        for (var i = 0; i < nums.Length - 1; i++)
        for (var j = i + 1; j < nums.Length; j++)
        {
            var a = nums[i].ToString().First() - '0';
            var b = nums[j].ToString().Last() - '0';
            result += GCD(a, b) == 1 ? 1 : 0;
        }

        return result;

        int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);
    }
}