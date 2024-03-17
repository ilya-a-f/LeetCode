public class Solution
{
    public int[] ReplaceElements(int[] arr)
    {
        var max = -1;

        for (var i = arr.Length - 1; i >= 0; i--)
        {
            var cur = arr[i];
            arr[i] = max;
            max = Math.Max(cur, max);
        }

        return arr;     
    }
}