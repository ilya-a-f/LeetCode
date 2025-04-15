public class Solution
{
    public int MaxLength(int[] nums)
    {
        var result = 2;
        var divisors = 0;

        for (int end = 0, beg = 0; end < nums.Length; end++)
        {
            var curr = PrimeDivisors(nums[end]);
            while ((divisors & curr) != 0)
                divisors ^= PrimeDivisors(nums[beg++]);

            divisors |= curr;
            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }

    int PrimeDivisors(int n) => n switch
    {
        1 => 0,
        2 => 1 << 2,
        3 => 1 << 3,
        4 => 1 << 2 | 1 << 2,
        5 => 1 << 5,
        6 => 1 << 2 | 1 << 3,
        7 => 1 << 7,
        8 => 1 << 2 | 1 << 2 | 1 << 2,
        9 => 1 << 3 | 1 << 3 | 1 << 3,
        10 => 1 << 2 | 1 << 5,
    };
}