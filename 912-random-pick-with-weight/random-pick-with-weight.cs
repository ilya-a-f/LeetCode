public class Solution
{
    public int[] sums = [];

    public Solution(int[] w, int s = 0) => sums = Array.ConvertAll(w, n => s += n);

    public int PickIndex() => Math.Abs(Array.BinarySearch(sums, Random()) + 1);

    public int Random() => System.Random.Shared.Next(sums[^1]);
}