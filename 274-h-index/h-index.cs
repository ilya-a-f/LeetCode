public class Solution
{
    public int HIndex(int[] citations)
    {
        Array.Sort(citations, (a, b) => b - a);

        for (var i = 0; i < citations.Length; i++)
            if (i >= citations[i])
                return i;

        return citations.Length;
    }
}