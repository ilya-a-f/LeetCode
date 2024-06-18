public class Solution
{
    public int MaxNumberOfAlloys(
        int n, int k, int budget,
        IList<IList<int>> composition,
        IList<int> stock, IList<int> cost)
    {
        //Console.WriteLine(CanCreateAlloysWithMachine(0, 1));

        var left = 1L;
        var right = (long)int.MaxValue;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CanCreateAlloys(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }
        

        return (int)right;
        
        //return 0;

        bool CanCreateAlloys(long alloys)
        {
            var canCreate = false;

            for (var i = 0; !canCreate && i < k; i++)
                canCreate |= CanCreateAlloysWithMachine(alloys, i);

            return canCreate;
        }

        bool CanCreateAlloysWithMachine(long alloys, int i)
        {
            //Console.WriteLine($"CanCreateAlloysWithMachine alloys={alloys}, i={i}");
            var money = 0L;
            
            for (var j = 0; j < n; j++)
            {
                var amount = 0L;
                amount += composition[i][j] * alloys;
                amount -= stock[j];
                money += Math.Max(amount * cost[j], 0);

                //Console.WriteLine($"j={j} amount={amount} cost={amount * cost[j]} money={money}");

                if (money > budget)
                    break;
            }

            return money <= budget;
        }
    }
}