public class Solution
{
    public int MaxNumberOfAlloys(
        int n, int k, int budget,
        IList<IList<int>> composition,
        IList<int> stock, IList<int> cost)
    {
        var left = 1;
        var right = int.MaxValue;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CanCreateAlloys(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }        

        return right;

        bool CanCreateAlloys(int alloys)
        {
            var canCreate = false;

            for (var i = 0; !canCreate && i < k; i++)
                canCreate |= CanCreateAlloysWithMachine(alloys, i);

            return canCreate;
        }

        bool CanCreateAlloysWithMachine(int alloys, int i)
        {
            var money = 0L;
            
            for (var j = 0; j < n; j++)
            {
                var amount = 1L * composition[i][j] * alloys - stock[j];
                money += Math.Max(amount * cost[j], 0);

                if (money > budget)
                    return false;
            }

            return true;
        }
    }
}