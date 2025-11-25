public class Solution
{
    public int SmallestRepunitDivByK(int k)
    {
        var mod = 0;
        var len = 0;
        var arr = new BitArray(k);

        while (arr[mod] ^= true)
        {
            len += 1;
            mod = (mod * 10 + 1) % k;

            if (mod == 0)
                return len;
        }

        return -1;
    }
}