public class Solution
{
    public int FindKthPositive(int[] arr, int k)
    {
        var lo = 0;
        var hi = arr.Length;

        while (lo < hi)
        {
            var i = lo + (hi - lo) / 2;

            if (arr[i] - i - 1 < k)
                lo = i + 1;
            else
                hi = i;
        }

        var last = arr.ElementAtOrDefault(lo - 1);
        var missing = last - (lo - 1) - 1;
        var need = k - missing;       
        return last + need;
    }
}