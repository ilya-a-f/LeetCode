public class Solution
{
    public int CountPartitions(int[] nums)
    {
        var sum = nums.Sum();
        var result = 0;

        for (var i = 0; i < nums.Length - 1; i++)
            if (int.IsEvenInteger(sum -= 2 * nums[i]))
                result += 1;

        return result;
    }
}