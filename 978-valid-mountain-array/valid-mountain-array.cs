public class Solution
{
    public bool ValidMountainArray(int[] arr)
    {
        var triples = arr.Zip(arr.Skip(1), arr.Skip(2));
        var peaks = triples.Count(t => t.First < t.Second && t.Second > t.Third);
        var valleys = triples.Count(t => t.First >= t.Second && t.Second <= t.Third);
        return peaks == 1 && valleys == 0;
    }
}