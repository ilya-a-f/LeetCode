public class Solution
{
    public int LastStoneWeightII(int[] stones)
    {
        var dp1 = new HashSet<int>();
        var dp2 = new HashSet<int>();
        var result = int.MaxValue;
        dp1.Add(0);

        foreach (var stone in stones)
        {
            dp2.Clear();
            result = int.MaxValue;

            foreach (var existing in dp1)
            {
                var stone1 = stone - existing;
                var stone2 = existing - stone;

                if (stone1 >= 0)
                    result = Math.Min(stone1, result);
                if (stone2 >= 0)
                    result = Math.Min(stone2, result);

                dp2.Add(stone1);
                dp2.Add(stone2);
            }

            (dp1, dp2) = (dp2, dp1);
        }

        return result;
    }
}