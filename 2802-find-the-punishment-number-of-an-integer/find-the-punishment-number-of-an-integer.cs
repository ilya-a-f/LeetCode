public class Solution
{
    const int MaxN = 1000;
    static Dictionary<int, bool> cache = new(MaxN);

    public int PunishmentNumber(int n)
    {
        var result = 0;

        for (var i = 1; i <= n; i++)
        {
            if (!cache.TryGetValue(i, out var canBePartitioned))
                cache[i] = canBePartitioned = TryPartition((i * i).ToString(), i);

            if (canBePartitioned)
                result += i * i;
        }

        return result;
    }

    public bool TryPartition(ReadOnlySpan<char> str, int sum)
    {
        if (sum < 0 || str.IsEmpty)
            return sum == 0;

        for (var i = 1; i <= str.Length; i++)
        {
            var num = int.Parse(str[..i]);

            if (TryPartition(str[i..], sum - num))
                return true;
        }

        return false;
    }
}