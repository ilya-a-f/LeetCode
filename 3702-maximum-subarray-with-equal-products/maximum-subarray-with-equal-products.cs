public class Solution
{
    static int[] primeDivisors = new int[11];

    static Solution()
    {
        for (var i = 2; i <= 10; i++)
        {
            if (primeDivisors[i] != 0)
                continue;
            
            for (var j = i; j <= 10; j += i)
                primeDivisors[j] |= 1 << i;
        }        
    }

    public int MaxLength(int[] nums)
    {
        var divisors = 0;
        var result = Math.Min(2, nums.Length);

        for (int end = 0, beg = 0; end < nums.Length; end++)
        {
            var curr = primeDivisors[nums[end]];

            while ((divisors & curr) != 0)
                divisors ^= primeDivisors[nums[beg++]];

            divisors |= curr;
            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }
}