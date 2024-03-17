public class Solution
{
    int max = -1;

    public int[] ReplaceElements(int[] arr)
    {
        var max = -1;

        for (var i = arr.Length - 1; i >= 0; i--)
        {
            (max, arr[i]) = (Math.Max(arr[i], max), max);
        }

        return arr;
    }
}