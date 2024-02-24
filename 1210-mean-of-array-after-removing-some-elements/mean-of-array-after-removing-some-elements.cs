public class Solution
{
    public double TrimMean(int[] arr) => arr
        .OrderBy(a => a)
        .Skip(arr.Length / 20)
        .SkipLast(arr.Length / 20)
        .Average();
}