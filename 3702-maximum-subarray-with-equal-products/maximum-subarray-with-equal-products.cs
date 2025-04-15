public class Solution
{
    static int[] divisors = GetDivisors(max: 10);

    public int MaxLength(int[] nums)
    {
        var divisorsInWindow = 0;
        var result = Math.Min(2, nums.Length);

        for (int end = 0, beg = 0; end < nums.Length; end++)
        {
            var divisorsToAdd = divisors[nums[end]];

            while ((divisorsToAdd & divisorsInWindow) != 0)
                divisorsInWindow ^= divisors[nums[beg++]];

            divisorsInWindow |= divisorsToAdd;
            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }

    static int[] GetDivisors(int max)
    {
        var divisors = new int[max + 1];

        for (var i = 2; i <= max; i += 1)
        for (var j = i; j <= max; j += i)
            divisors[j] |= 1 << i;

        return divisors;
    }
}