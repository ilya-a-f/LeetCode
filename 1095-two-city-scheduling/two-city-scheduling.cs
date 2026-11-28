public class Solution
{
    public int TwoCitySchedCost(int[][] costs)
    {
        var result = 0;
        var n = costs.Length / 2;
        var visited = new HashSet<int>();
        var list = new List<(int Cost, int Person)>();
        list.EnsureCapacity(costs.Length * 2);

        for (var i = 0; i < costs.Length; i++)
        {
            var aCost = costs[i][0];
            var bCost = costs[i][1];
            list.Add((-Math.Abs(aCost - bCost), i));
        }

        list.Sort();
        var countA = 0;
        var countB = 0;

        foreach (var (_, i) in list)
        {
            if (costs[i][0] <= costs[i][1] && countA < n || countB >= n)
            {
                result += costs[i][0];
                countA += 1;
            }
            else
            {
                result += costs[i][1];
                countB += 1;
            }
        }

        return result;
    }
}