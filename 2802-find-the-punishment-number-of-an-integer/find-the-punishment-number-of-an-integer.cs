public class Solution
{
    const int Max = 1000;
    static List<int> cache = new();

    static Solution()
    {
        for (var i = 1; i <= Max; i++)
        {
            var str = (i * i).ToString();

            if (Partition(str, i))
                cache.Add(i * i);
        }
    }

    public static bool Partition(ReadOnlySpan<char> str, int sum)
    {
        if (str.IsEmpty)
            return sum == 0;
        
        for (var i = 1; i <= str.Length; i++)
        {
            var part = int.Parse(str[..i]);

            if (Partition(str[i..], sum - part))
                return true;
        }

        return false;
    }

    public int PunishmentNumber(int n) =>
        cache.TakeWhile(i => i <= n * n).Sum();
}