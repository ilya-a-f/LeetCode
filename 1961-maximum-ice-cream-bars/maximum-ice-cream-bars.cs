public class Solution
{
    public int MaxIceCream(int[] costs, int coins)
    {
        var result = 0;
        var maxCost = costs.Max();
        var counter = new int[maxCost + 1];

        foreach (var cost in costs)
            counter[cost] += 1;

        for (var i = 1; i <= maxCost && i <= coins; i++)
        {
            var canTake = Math.Min(counter[i], coins / i);
            coins -= canTake * i;
            result += canTake;
        }

        return result;
    }
}