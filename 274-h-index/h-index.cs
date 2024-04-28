public class Solution
{
    public int HIndex(int[] citations)
    {
        Array.Sort(citations, (a, b) => b - a);
        return citations.Where((c, i) => c >= i + 1).Count();
    }
}