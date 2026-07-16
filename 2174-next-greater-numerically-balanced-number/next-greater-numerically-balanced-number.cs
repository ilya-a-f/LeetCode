public class Solution
{
    static List<int> BeatuifulNumbers = InitBeautifulNumbers(1_000_000);

    public int NextBeautifulNumber(int n)
    {
        var i = BeatuifulNumbers.BinarySearch(n);
        var next = Math.Abs(i + 1);
        return BeatuifulNumbers[next];
    }

    static List<int> InitBeautifulNumbers(int maxN)
    {
        var list = new List<int>();

        for (var i = 0; i <= maxN; i++)
        {
            if (IsBeautifulNumber(i))
                list.Add(i);
        }

        for (var i = maxN + 1;; i++)
        {
            if (IsBeautifulNumber(i))
            {
                list.Add(i);
                break;
            }
        }

        return list;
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