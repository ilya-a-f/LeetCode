public class Solution
{
    public int FindTheDistanceValue(int[] arr1, int[] arr2, int d)
    {
        var result = 0;
        Array.Sort(arr2);

        foreach (var n in arr1)
        {
            var beg = Array.BinarySearch(arr2, n - d);
            var end = Array.BinarySearch(arr2, n + d + 1);
            beg = beg < 0 ? ~beg : beg;
            end = end < 0 ? ~end : end;
            result += beg == end ? 1 : 0;
        }

        return result;
    }
}