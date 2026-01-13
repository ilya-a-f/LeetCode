public class Solution
{
    public int MinMoves(int[] nums)
    {
        var sum = 0;
        var min = int.MaxValue;

        foreach (var num in nums)
        {
            sum += num;
            min = Math.Min(min, num);
        }

        return sum - min * nums.Length;
    }
}