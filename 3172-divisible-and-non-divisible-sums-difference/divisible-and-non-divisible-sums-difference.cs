public class Solution
{
    public int DifferenceOfSums(int n, int m)
    {
        var gr = Enumerable.Range(1, n).ToLookup(i => i % m != 0);
        return gr[true].Sum() - gr[false].Sum();
    }
}