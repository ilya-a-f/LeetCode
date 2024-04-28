public class Solution
{
    public int HIndex(int[] citations)
    {
        var cits = citations.OrderDescending().ToList();
        return Enumerable.Range(0, cits.Count).FirstOrDefault(i => cits[i] <= i, cits.Count);
    }
}