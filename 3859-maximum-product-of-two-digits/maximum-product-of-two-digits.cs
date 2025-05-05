public class Solution
{
    public int MaxProduct(int n)
    {
        int max1 = 0, max2 = 0, temp = 0;

        for (; n > 0; n /= 10)
        {
            temp = Math.Min(max1, n % 10);
            max1 = Math.Max(max1, n % 10);
            max2 = Math.Max(max2, temp);
        }

        return max1 * max2;
    }
}