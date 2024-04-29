public class Solution
{
    public int FindNonMinOrMax(int[] nums) => nums switch
    {
        [var a, var b, var c, ..] => nums.Take(3).Order().ElementAt(1),
        _ => -1,
    };
}