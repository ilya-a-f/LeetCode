public class Solution
{
    public int LastStoneWeightII(int[] stones)
    {
        var sum = stones.Sum();
        var dp1 = new BitArray(sum + 1);
        var dp2 = new BitArray(sum + 1);
        var result = int.MaxValue;
        dp1[0] = true;

        foreach (var stone in stones)
        {
            dp2.SetAll(false);
            result = int.MaxValue;

            for (var i = 0; i < dp1.Length; i++)
            {
                var stone1 = stone - i;
                if (dp1[i] && stone1 >= 0)
                {
                    result = Math.Min(stone1, result);
                    dp2[stone1] = true;
                }
                
                var stone2 = i - stone;
                if (dp1[i] && stone2 >= 0)
                {
                    result = Math.Min(stone2, result);
                    dp2[stone2] = true;
                }

                var stone3 = i + stone;
                if (dp1[i] && stone3 <= sum)
                {
                    result = Math.Min(stone3, result);
                    dp2[stone3] = true;
                }
            }

            (dp1, dp2) = (dp2, dp1);
        }

        return result;
    }
}