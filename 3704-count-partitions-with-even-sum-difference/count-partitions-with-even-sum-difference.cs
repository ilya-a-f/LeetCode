public class Solution
{
    public int CountPartitions(int[] nums)
    {
        var sum = 0;
        var result = 0;

        foreach (var num in nums)
            sum += num;

        foreach (var num in nums.SkipLast(1))
            if (int.IsEvenInteger(sum -= 2 * num))
                result += 1;

        return result;
    }
}