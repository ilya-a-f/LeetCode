public class Solution
{
    public int LastStoneWeightII(int[] stones)
    {
        var total = stones.Sum();
        var cache = new Dictionary<(int, int), int>();
        return Search(0, 0);

        int Search(int index, int sum)
        {
            var key = (index, sum);
            if (cache.TryGetValue(key, out var result))
                return result;

            if (index == stones.Length)
                return cache[key] = Math.Abs(2 * sum - total);

            var op1 = Search(index + 1, sum + stones[index]);
            var op2 = Search(index + 1, sum);
            return cache[key] = Math.Min(op1, op2);
        }
    }
}