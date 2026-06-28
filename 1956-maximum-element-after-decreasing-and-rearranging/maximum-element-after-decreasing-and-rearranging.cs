public class Solution
{
    public int MaximumElementAfterDecrementingAndRearranging(int[] arr)
    {
        var result = 1;
        Array.Sort(arr);

        for (var i = 1; i < arr.Length; i++)
            result = Math.Min(arr[i], result + 1);

        return result;
    }
}