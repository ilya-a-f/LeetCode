public class Solution
{
    public long MinimalKSum(int[] nums, int k)
    {        
        var prev = 1;
        var result = 0L;
        Array.Sort(nums);

        foreach (var curr in nums)
        {
            var n = Math.Min(curr - prev, k);
            n = Math.Max(n, 0);
            result += SumAP(prev, n);
            prev = curr + 1;

            if ((k -= n) == 0)
                break;
        }

        result += SumAP(prev, k);
        return result;

        // Sum of Arithmetic Progression
        long SumAP(int a, int n, int d = 1) =>
            (2L * a + d * (n - 1)) * n / 2;
    }
}