public class Solution
{
    public int MinDeletions(int[] nums)
    {
        var prev = 0;
        var result = 0;

        foreach (var num in nums)
        {
            if (prev != num)
                prev = num;
            else
                result++;
        }

        return result;
    }
}