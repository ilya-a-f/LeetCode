public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        var dp = nums.Select(num => num == key).ToArray();

        while (k-- > 0)
        {
            var next = Enumerable.Range(0, nums.Length)
                .Select(i => dp[i] ||
                    dp.ElementAtOrDefault(i - 1) ||
                    dp.ElementAtOrDefault(i + 1))
                .ToArray();

            dp = next;
        }

        return [..Enumerable.Range(0, nums.Length).Where(i => dp[i])];
    }
}