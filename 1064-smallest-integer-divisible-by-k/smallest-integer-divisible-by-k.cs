public class Solution
{
    public int SmallestRepunitDivByK(int k)
    {
        var mod = 0;
        var len = 0;
        var set = new BitArray(k);

        while (set[mod] = !set[mod])
        {
            len += 1;
            mod = (mod * 10 + 1) % k;
            if (mod == 0)
                return len;
        }

        return -1;
    }
}