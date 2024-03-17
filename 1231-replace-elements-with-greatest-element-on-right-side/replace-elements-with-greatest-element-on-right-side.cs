public class Solution
{
    public int[] ReplaceElements(int[] arr)
    {
        var max = -1;

        for (var i = 1; i <= arr.Length; i++)
        {
            var tmp = arr[^i];
            arr[^i] = max;
            max = Math.Max(tmp, max);
        }

        return arr;
    }
}