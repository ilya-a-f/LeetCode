public class Solution
{
    static int[] divisors = InitDivisors(max: 10);

    public int MaxLength(int[] nums)
    {
        var result = Math.Min(nums.Length, 2);
        var hasDivisors = 0;

        for (int beg = 0, end = 0; end < nums.Length; end++)
        {
            var newDivisors = divisors[nums[end]];

            while ((newDivisors & hasDivisors) != 0)
                hasDivisors ^= divisors[nums[beg++]];

            hasDivisors |= newDivisors;
            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }

    static int[] InitDivisors(int max)
    {
        var divisors = new int[max + 1];

        for (var i = 2; i <= max; i += 1)
        for (var j = i; j <= max; j += i)
            // 'j' is divisible by 'i'
            divisors[j] |= 1 << i;

        return divisors;
    }
}