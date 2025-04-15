public class Solution
{
    public int MaxLength(int[] nums)
    {
        var result = 2;
        var divisors = 0;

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

    static int[] primeDivisors = new int[11];

    static Solution()
    {
        for (var i = 0; i <= 10; i++)
        foreach (var div in primeDivisorsDict[i])
            primeDivisors[i] |= 1 << div;
    }

    static Dictionary<int, int[]> primeDivisorsDict = new()
    {
        [0] =  [],
        [1] =  [],
        [2] =  [2],
        [3] =  [3],
        [4] =  [2, 2],
        [5] =  [5],
        [6] =  [2, 3],
        [7] =  [7],
        [8] =  [2, 2, 2],
        [9] =  [3, 3, 3],
        [10] = [2, 5],
    };


}