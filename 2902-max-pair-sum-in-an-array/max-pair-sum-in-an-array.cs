public class Solution
{
    public int MaxSum(int[] nums)
    {
        var result = -1;
        var maxNums = new int[10];
        Array.Fill(maxNums, int.MinValue);

        foreach (var num in nums)
        {
            var i = num.ToString().Max() - '0';
            result = Math.Max(result, num + maxNums[i]);
            maxNums[i] = Math.Max(num, maxNums[i]);
        }

        return result;
    }
}