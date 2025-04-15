public class Solution
{
    static int[] divisors = InitDivisors(max: 10);

    public int MaxLength(int[] nums)
    {
        var left = 0;
        var hasDivisors = 0;
        var result = Math.Min(nums.Length, 2);

        for (var right = 0; right < nums.Length; right++)
        {
            var newDivisors = divisors[nums[right]];

            while ((newDivisors & hasDivisors) != 0)
                hasDivisors ^= divisors[nums[left++]];

            result = Math.Max(result, right - left + 1);
            hasDivisors |= newDivisors;
        }

        return result;
    }

    static int[] InitDivisors(int max)
    {
        var divisors = new int[max + 1];

        for (var i = 2; i <= max; i += 1)
        for (var j = i; j <= max; j += i)
        {
            // 'j' is divisible by 'i'
            divisors[j] |= 1 << i;
        }

        return divisors;
    }
}