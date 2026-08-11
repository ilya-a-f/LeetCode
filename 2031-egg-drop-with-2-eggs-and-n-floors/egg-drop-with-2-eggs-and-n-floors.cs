public class Solution
{
    public int TwoEggDrop(int n)
    {
        var cache = new int[n + 1];
        Array.Fill(cache, int.MaxValue);
        return EggDrop(n, eggs: 2);

        int EggDrop(int curr, int eggs)
        {
            if (eggs == 1)
                return curr;

            var res = cache[curr];
            if (res != int.MaxValue)
                return res;

            for (var i = 1; i <= curr; i++)
            {
                var op = EggDrop(curr - i, eggs) + 1;
                res = Math.Min(res, Math.Max(i, op));
            }

            return cache[curr] = res;
        }
    }
}