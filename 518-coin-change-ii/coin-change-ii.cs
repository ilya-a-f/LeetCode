public class Solution
{
    public int Change(int amount, int[] coins)
    {
        var cache = new Dictionary<(int, int), int>();
        return Search(amount, 0);

        int Search(int rest, int index)
        {
            if (rest == 0)
                return 1;
            
            if (rest < 0)
                return 0;

            if (index == coins.Length)
                return 0;

            var key = (rest, index);
            if (cache.TryGetValue(key, out var result))
                return result;

            var op1 = Search(rest, index + 1);
            var op2 = Search(rest - coins[index], index);
            return cache[key] = op1 + op2;
        }
    }
}