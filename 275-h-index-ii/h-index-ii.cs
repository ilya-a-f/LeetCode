public class Solution
{
    public int HIndex(int[] citations)
    {
        var left = 0;
        var right = citations.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (citations.Length - mid > citations[mid])
            {
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }

        return citations.Length - left;
    }
}