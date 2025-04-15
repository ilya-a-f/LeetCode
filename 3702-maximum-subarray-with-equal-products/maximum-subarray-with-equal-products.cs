public class Solution
{
    static IReadOnlyList<int> primeDivisors = GetPrimeDivisors(max: 10);

    public int MaxLength(int[] nums)
    {
        var divisorsInWindow = 0;
        var result = Math.Min(2, nums.Length);

        for (int end = 0, beg = 0; end < nums.Length; end++)
        {
            var newDivisors = primeDivisors[nums[end]];

            while ((newDivisors & divisorsInWindow) != 0)
                divisorsInWindow ^= primeDivisors[nums[beg++]];

            divisorsInWindow |= newDivisors;
            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }

    static int[] GetPrimeDivisors(int max)
    {
        var divisors = new int[max + 1];

        for (var i = 2; i <= max; i++)
        {
            if (divisors[i] == 0)
            {
                for (var j = i; j <= max; j += i)
                    divisors[j] |= 1 << i;
            }
        }

        return divisors;
    }
}