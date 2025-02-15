public class Solution
{
    const int MaxN = 1000;

    static List<int> cache = Enumerable.Range(1, MaxN)
        .Where(i => TryPartition((i * i).ToString(), i))
        .ToList();

    public static bool TryPartition(ReadOnlySpan<char> str, int sum)
    {
        if (sum < 0)
            return false;

        if (str.IsEmpty)
            return sum == 0;      

        for (var i = 1; i <= str.Length; i++)
        {
            var num = int.Parse(str[..i]);

            if (TryPartition(str[i..], sum - num))
                return true;
        }

        return false;
    }

    public int PunishmentNumber(int n)
    {
        return cache.TakeWhile(i => i <= n).Sum(i => i * i);
    }
}