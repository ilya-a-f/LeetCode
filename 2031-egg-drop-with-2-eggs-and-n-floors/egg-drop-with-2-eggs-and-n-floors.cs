public class Solution
{
    public int TwoEggDrop(int n)
    {
        var cache = new Dictionary<int, int>();
        return EggDrop(n, eggs: 2);

        int EggDrop(int curr, int eggs)
        {
            if (eggs == 1)
                return curr;

            var res = cache.GetValueOrDefault(curr, int.MaxValue);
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