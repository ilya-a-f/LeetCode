public class Solution
{
    public int LastStoneWeightII(int[] stones)
    {
        var dp = new HashSet<int>();
        dp.Add(0);

        foreach (var stone in stones)
        {
            var newDp = new HashSet<int>();

            foreach (var existing in dp)
            {
                newDp.Add(stone - existing);
                newDp.Add(existing - stone);
            }

            dp = newDp;
        }

        return dp.Where(s => s >= 0).DefaultIfEmpty(0).Min();
    }
}