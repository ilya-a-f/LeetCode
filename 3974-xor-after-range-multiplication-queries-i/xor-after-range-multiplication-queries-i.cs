public class Solution
{
    const int Mod = 1_000_000_007;

    public int XorAfterQueries(int[] nums, int[][] queries)
    {
        foreach (var query in queries)
        {
            var l = query[0];
            var r = query[1];
            var k = query[2];
            var v = query[3];

            for (var idx = l; idx <= r; idx += k)
            {
                var num = 1L * nums[idx] * v;
                nums[idx] = (int)(num % Mod);
            }
        }

        var result = 0;
        foreach (var num in nums)
            result ^= num;

        return result;
    }
}