public class Solution
{
    public int SmallestRepunitDivByK(int k)
    {
        var n = 0;
        var length = 0;
        var set = new HashSet<int>();

        while (set.Add(n))
        {
            n = (n * 10 + 1) % k;
            length += 1;

            if (n == 0)
                return length;
        }

        return -1;
    }
}