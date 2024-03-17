public class Solution
{
    public int[] ReplaceElements(int[] arr)
    {
        var max = -1;

        for (var i = 1; i <= arr.Length; i++)
        {
            max = Math.Max(arr[^i], arr[^i] = max);
        }

        return arr;
    }
}