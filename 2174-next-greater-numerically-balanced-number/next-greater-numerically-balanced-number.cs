public class Solution
{
    public int NextBeautifulNumber(int n)
    {
        do
        {
            n++;
        }
        while(!IsBeautiful(n));

        return n;
    }

    static bool IsBeautiful(int num)
    {
        Span<int> freq = stackalloc int[10];

        while (num > 0)
        {
            (num, var rem) = int.DivRem(num, 10);
            freq[rem]++;
        }

        for (var i = 0; i < freq.Length; i++)
        {
            if (freq[i] != 0 && freq[i] != i)
                return false;
        }

        return true;
    }
}