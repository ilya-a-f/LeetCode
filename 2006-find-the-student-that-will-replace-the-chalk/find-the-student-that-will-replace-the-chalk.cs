public class Solution
{
    public int ChalkReplacer(int[] chalk, int k)
    {
        var sum = 0L;
        var prefix = Array.ConvertAll(chalk, c => sum += c);
        return Math.Abs(Array.BinarySearch(prefix, k % prefix[^1]) + 1);
    }
}