public class Solution
{
    public int MaximumElementAfterDecrementingAndRearranging(int[] arr)
    {
        Array.Sort(arr);
        arr[0] = 1;

        for (var i = 1; i < arr.Length; i++)
            arr[i] = Math.Min(arr[i - 1] + 1, arr[i]);

        return arr[^1];
    }
}