public class Solution
{
    public int TwoEggDrop(int n)
    {
        var cache = new int[n + 1];
        Array.Fill(cache, int.MaxValue);

        for (var curr = 0; curr <= n; curr++)
        for (var prev = 1; prev <= curr; prev++)
        {
            var op = Math.Max(prev, cache[curr - prev] + 1);
            cache[curr] = Math.Min(cache[curr], op);
        }

        return cache[n];
    }
}