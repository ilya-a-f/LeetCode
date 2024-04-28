public class Solution
{
    public int SumOfEncryptedInt(int[] nums) => nums.Sum(num => encrypt(num));

    int encrypt(int x)
    {
        var max = 0;
        var result = 0;

        while (x > 0)
        {
            max = Math.Max(max, x % 10);
            result = result * 10 + 1;
            x /= 10;
        }

        return result * max;
    }
}