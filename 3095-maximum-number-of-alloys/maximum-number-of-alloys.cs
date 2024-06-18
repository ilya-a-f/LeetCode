public class Solution
{
    public int MaxNumberOfAlloys(
        int n, int k, int budget,
        IList<IList<int>> composition,
        IList<int> stock, IList<int> cost)
    {
        var left = 1;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CanCreateAlloys(mid))
                left = mid + 1;
            else
                right = mid;
        }

        return left - 1;

        bool CanCreateAlloys(int alloys)
        {
            for (var i = 0; i < k; i++)
            {
                var money = 0L;
            
                for (var j = 0; j < n; j++)
                {
                    var amount = 1L * composition[i][j] * alloys - stock[j];
                    money += Math.Max(amount * cost[j], 0);

                    if (money > budget)
                        break;
                }

                if (money <= budget)
                    return true;
            }

            return false;
        }
    }
}