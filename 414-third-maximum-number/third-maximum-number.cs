public class Solution
{
    public int ThirdMax(int[] nums) =>
        nums.Distinct().OrderDescending().Take(3).ToArray() switch
        {
            [_, _, var t] => t,
            [var f, ..] => f,
        };
}