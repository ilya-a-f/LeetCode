public class Solution
{
    public int LongestBalanced(int[] nums)
    {
        var result = 0;
        var balance = 0;
        var distinct = new HashSet<int>();

        for (var i = 0; i < nums.Length; i++, distinct.Clear(), balance = 0)
        for (var j = i; j < nums.Length; j++)
        {
            if (int.IsEvenInteger(nums[j]) && distinct.Add(nums[j]))
                balance += 1;

            if (int.IsOddInteger(nums[j]) && distinct.Add(nums[j]))
                balance -= 1;

            if (balance == 0)
                result = Math.Max(result, j - i + 1);
        }

        return result;
    }
}