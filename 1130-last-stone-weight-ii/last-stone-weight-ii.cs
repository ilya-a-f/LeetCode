public class Solution
{
    public int LastStoneWeightII(int[] stones)
    {
        var totalSum = stones.Sum();
        var cache = new Dictionary<(int, int), int>();

        //for (var i = 0; i < stones.Length; i++)
        return Search(index: stones.Length - 1, currentSum: 0);

        int Search(int index, int currentSum)
        {
            if (index == 0)
                return Math.Abs(2 * currentSum - totalSum);

            var key = (index, currentSum);
            if (cache.TryGetValue(key, out var result))
                return result;

            var op1 = Search(index - 1, currentSum + stones[index]);
            var op2 = Search(index - 1, currentSum);
            return cache[key] = Math.Min(op1, op2);
        }
    }
}