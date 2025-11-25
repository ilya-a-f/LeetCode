public class Solution
{
    public int SmallestRepunitDivByK(int k)
    {
        var n = 0;
        var set = new BitArray(k);

        for (var len = 1; set[n] = !set[n]; len++)
        {
            n = (n * 10 + 1) % k;

            if (n == 0)
                return len;
        }

        return -1;
    }
}