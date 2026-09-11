public class Solution
{
    public int LongestBalanced(int[] nums)
    {
        var result = 0;
        var distinct = new HashSet<int>();

        for (var i = 0; i < nums.Length; i++)
        {
            distinct.Clear();
            var balance = 0;

            for (var j = i; j < nums.Length; j++)
            {
                if (distinct.Add(nums[j]))
                    balance += nums[j] % 2 == 0 ? +1 : -1;

                if (balance == 0)
                    result = Math.Max(result, j - i + 1);
            }
        }

        return result;
    }
}