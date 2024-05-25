public class Solution
{
    public int[] sums = [];

    public Solution(int[] w)
    {
        var sum = 0;
        sums = Array.ConvertAll(w, n => sum += n);
    }
    
    public int PickIndex()
    {
        var random = Random.Shared.Next(sums[^1]);
        return Math.Abs(Array.BinarySearch(sums, random) + 1);
    }
}