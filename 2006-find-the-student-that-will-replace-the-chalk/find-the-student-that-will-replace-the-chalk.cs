public class Solution
{
    public int ChalkReplacer(int[] chalk, int k)
    {
        var sum = 0L;
        var prefix = Array.ConvertAll(chalk, c => sum += c);
        var index = Array.BinarySearch(prefix, k % prefix[^1]);
        return Math.Abs(index + 1);
    }
}