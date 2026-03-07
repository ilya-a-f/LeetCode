public class Solution
{
    public int MinCost(int n)
    {
        var cost = 0;

        for (var i = 1; i < n; i++)
            cost += i;

        return cost;
    }
}