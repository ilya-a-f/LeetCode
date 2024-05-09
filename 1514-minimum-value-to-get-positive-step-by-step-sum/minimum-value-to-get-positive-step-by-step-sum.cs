public class Solution
{
    public int MinStartValue(int[] nums)
    {
        var val = 0;
        var min = Math.Min(0, nums.Min(num => val += num));
        //Console.WriteLine(min);
        return Math.Abs(1 - min);
    }
}