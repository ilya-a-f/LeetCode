public class Solution
{
    public double TrimMean(int[] arr) => arr
        .OrderBy(a => a)
        .Skip(arr.Length / 20)
        .Take(arr.Length - (arr.Length / 10))
        .Sum() / (arr.Length * 0.9);
}