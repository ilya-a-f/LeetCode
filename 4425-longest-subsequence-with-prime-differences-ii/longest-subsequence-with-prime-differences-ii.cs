public class Solution {
    public int LongestGoodSubsequence(int[] nums) {
        var aux = new int[nums.Length];
        aux[aux.Length - 1] = 1;
        for (int i = aux.Length - 2; i >= 0; i--)
        {
            var val = 0;
            for (int j = i + 1; j < nums.Length; j++)
            {
                var diff = Math.Abs(nums[j] - nums[i]);
                if (IsPrime4(diff))
                {
                    val = Math.Max(val, aux[j]);
                }
            }
            val++;
            aux[i] = val;
        }
        var rs = 1;
        for (int i = 0; i < aux.Length; i++)
        {
            rs = Math.Max(rs, aux[i]);
        }
        return rs;
    }
    private bool IsPrime4(int n)
    {
        if (n < 2) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;
        var limit = (int)Math.Sqrt(n);
        for (int i = 3; i <= limit; i += 2)
        {
            if (n % i == 0) return false;
        }
        return true;
    }
}