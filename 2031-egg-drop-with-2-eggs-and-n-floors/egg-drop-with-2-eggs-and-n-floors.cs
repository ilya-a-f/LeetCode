public class Solution
{
    public int TwoEggDrop(int n)
    {
        var cache = new int[n + 1];
        Array.Fill(cache, int.MaxValue);

        for (var curr = 0; curr <= n; curr++)
        {
            for (var i = 1; i <= curr; i++)
            {
                var op = Math.Max(i, cache[curr - i] + 1);
                cache[curr] = Math.Min(cache[curr], op);
            }
        }

        return cache[n];
    }
}