public class Solution {
    public int MaxCapacity(int[] costs, int[] capacity, int budget) {
        int len = costs.Length, res = 0;
        int[,] dp = new int[budget+1, 3];
        
        for(int i = 0; i < len; i++)
        {
            int curCost = costs[i], curCap = capacity[i];
            if(curCost >= budget)
                continue;

            res = Math.Max(res, curCap);
            if(dp[curCost,1] <= curCap)
            {
                dp[curCost, 0] = dp[curCost, 1];
                dp[curCost, 1] = curCap;
            }
            else if(dp[curCost, 0] < curCap)
                dp[curCost, 0] = curCap;
        }

        for(int i = 1; i <= budget; i++)
        {
            dp[i, 2] = Math.Max(dp[i-1, 2], dp[i, 1]);
            if(i*2 < budget)
                res = Math.Max(dp[i,0]+dp[i,1], res);
        }

        for(int i = 1; i < budget; i++)
        {
            int preId = Math.Min(i-1, budget-1-i);
            res = Math.Max(res, dp[preId,2]+dp[i,1]);
        }

        return res;
    }
}