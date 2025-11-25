public class Solution
{
    public int SmallestRepunitDivByK(int k)
    {
        var n = 0;

        for (var i = 1; i <= k; i++)
        {
            n = (n * 10 + 1) % k;

            if (n == 0)
                return i;
        }

        return -1;
    }
}