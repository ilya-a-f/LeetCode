public class Solution
{
    public int MaximumSaleItems(int[][] items, int budget)
    {
        var n = items.Length;
        var totals = new int[n];
        var minPrice = int.MaxValue;
        
        for (var i = 0; i < items.Length; i++)
        {
            var factor = items[i][0];
            var price = items[i][1];
            var total = 1;
            minPrice = Math.Min(price, minPrice);

            for (var j = 0; j < items.Length; j++)
            {
                if (i != j && items[j][0] % factor == 0)
                    total += 1;
            }

            totals[i] = total;
        }

        //Console.WriteLine($"n={n} minPrice={minPrice}");
        //Console.WriteLine(string.Join(',', totals));
        
        var memo = new Dictionary<(int, int), int>();
        return Dfs(budget, 0);

        int Dfs(int budget, int i, int level = 0)
        {
            //var pad = new string('\t', level);
            //Console.WriteLine($"{pad}budget={budget}, i={i}");
            if (budget == 0)
                return 0;

            if (i == n)
                return budget / minPrice;

            if (memo.TryGetValue((budget, i), out var res))
                return res;

            var pick = 0;
            var notPick = 0;
            ///var rest = 0;

            /*
            if (minPrice <= budget)
            {
                rest = 1 + Dfs(budget - minPrice, i, level + 1);
            }
            */            

            if (items[i][1] <= budget)
            {
                pick = totals[i] + Dfs(budget - items[i][1], i + 1, level + 1);
            }

            notPick = Dfs(budget, i + 1, level + 1);
            res = Math.Max(pick, notPick);
            //Console.WriteLine($"{pad}pick={pick} notPick={notPick} rest={rest} res={res}");
            
            return memo[(budget, i)] = res;
        }
    }
}