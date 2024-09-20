public class Solution
{
    public int MissingNumber(int[] arr)
    {
        var d = (arr[^1] - arr[0]) / arr.Length;
        var n = arr[0];

        foreach (var a in arr)
        {
            if (a != n)
                break;

            n += d;
        }

        return n;
    }
}