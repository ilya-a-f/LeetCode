public class Solution
{
    public int SumOfEncryptedInt(int[] nums) => nums.Sum(num => encrypt(num));

    int encrypt(int x)
    {
        var n = 0;
        var max = 0;
        var result = 0;

        while (x > 0)
        {
            max = Math.Max(max, x % 10);
            x /= 10;
            n += 1;
        }

        while (--n >= 0)
        {
            result = result * 10 + max;
        }

        return result;
    }
}