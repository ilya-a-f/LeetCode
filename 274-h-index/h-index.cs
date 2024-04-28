public class Solution
{
    public int HIndex(int[] citations)
    {
        Array.Sort(citations, (a, b) => b - a);

        return Enumerable.Range(0, citations.Length)
            .FirstOrDefault(i => i >= citations[i], citations.Length);
    }
}