public class Solution
{
    public int MaximumElementAfterDecrementingAndRearranging(int[] arr)
    {
        var result = 0;
        Array.Sort(arr);

        for (var i = 0; i < arr.Length; i++)
            result = Math.Min(arr[i], result + 1);

        return result;
    }
}