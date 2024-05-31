public class Solution
{
    public int ChalkReplacer(int[] chalk, int k)
    {
        var sum = 0L;
        var prefix = new long[chalk.Length];
        for (var i = 0; i < chalk.Length; i++)
            prefix[i] = sum += chalk[i];
        return Math.Abs(Array.BinarySearch(prefix, k % prefix[^1]) + 1);
    }
}