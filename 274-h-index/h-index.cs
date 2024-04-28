public class Solution
{
    public int HIndex(int[] citations)
    {
        Array.Sort(citations, (a, b) => b - a);
        return citations.TakeWhile((c, i) => c > i).Count();
    }
}