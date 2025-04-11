public class Solution
{
    public int MaxSum(int[] nums)
    {
        var sum = 0;
        var max = int.MinValue;
        var unique = new HashSet<int>();

        foreach (var num in nums)
        {
            max = Math.Max(max, num);

            if (num >= 0 && unique.Add(num))
                sum += num;
        }

        return int.IsNegative(max) ? max : sum;
    }
}