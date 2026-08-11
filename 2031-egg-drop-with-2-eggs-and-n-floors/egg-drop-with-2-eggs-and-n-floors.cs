public class Solution
{
    public int TwoEggDrop(int n)
    {
        var cache = new Dictionary<int, int>();
        return EggDrop(n, eggs: 2);

        int EggDrop(int curr, int eggs)
        {
            if (eggs == 0)
                throw new Exception("invalid");

            if (eggs == 1)
                return curr;

            var res = cache.GetValueOrDefault(curr, int.MaxValue);
            if (res != int.MaxValue)
                return res;

            for (var i = 1; i <= curr; i++)
            {
                var op1 = 1 + EggDrop(i - 1, eggs - 1);
                var op2 = 1 + EggDrop(curr - i, eggs);
                var op = Math.Max(op1, op2);
                res = Math.Min(res, op);
            }

            return cache[curr] = res;
        }
    }
}