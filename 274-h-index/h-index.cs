public class Solution
{
    public int HIndex(int[] citations)
    {
        Array.Sort(citations);
        Array.Reverse(citations);

        for (var i = 0; i < citations.Length; i++)
        {
            if (citations[i] > i)
                continue;
            else
                return i;
        }

        return citations.Length;
    }
}