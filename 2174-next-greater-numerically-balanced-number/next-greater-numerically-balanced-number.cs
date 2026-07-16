public class Solution
{
    const int MaxN = 1_000_000;
    static List<int> BeatuifulNumbers = InitBeautifulNumbers(MaxN);

    static List<int> InitBeautifulNumbers(int maxN)
    {
        var list = new List<int>();

        for (var i = 0; i <= maxN; i++)
        {
            if (IsBeautifulNumber(i))
                list.Add(i);
        }

        for (var i = maxN;;i++)
        {
            if (IsBeautifulNumber(i))
            {
                list.Add(i);
                break;
            }
        }

        return list;
    }

    public int NextBeautifulNumber(int n)
    {
        var i = BeatuifulNumbers.BinarySearch(n);
        i = i < 0 ? ~i : i + 1;
        return BeatuifulNumbers[i];
    }

    static bool IsBeautifulNumber(int num)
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