public class Solution
{
    public int MaxProduct(int[] nums)
    {
        var cur = 1;
        var maxNeg = int.MinValue;
        var minNeg = int.MaxValue;
        var res = int.MinValue;
        var countNeg = 0;

        foreach (var num in nums)
        {
            res = Math.Max(res, num);
            cur *= num;

            switch (cur)
            {
                case 0:
                    cur = 1;
                    maxNeg = int.MinValue;
                    minNeg = int.MaxValue;
                    countNeg = 0;
                    break;

                case < 0:
                    countNeg += 1;
                    minNeg = Math.Min(minNeg, cur);
                    maxNeg = Math.Max(maxNeg, cur);
                    if (countNeg >= 2)
                        res = Math.Max(res, minNeg / maxNeg);
                    break;
                
                case > 0:
                    res = Math.Max(res, cur);
                    break;
            }
        }

        return res;
    }
}