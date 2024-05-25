public class Solution
{
    public int[] sums = [];

    public Solution(int[] w, int sum = 0) => sums = Array.ConvertAll(w, n => sum += n);

    public int PickIndex() => Math.Abs(Array.BinarySearch(sums, Random()) + 1);

    public int Random() => System.Random.Shared.Next(sums[^1]);
}