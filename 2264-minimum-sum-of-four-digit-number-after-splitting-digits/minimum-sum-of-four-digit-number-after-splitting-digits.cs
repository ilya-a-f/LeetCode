public class Solution
{
    public int MinimumSum(int num)
    {
        var nums = num.ToString().Order().ToArray();
        var num1 = int.Parse($"{nums[0]}{nums[2]}");
        var num2 = int.Parse($"{nums[1]}{nums[3]}");
        return num1 + num2;
    }
}