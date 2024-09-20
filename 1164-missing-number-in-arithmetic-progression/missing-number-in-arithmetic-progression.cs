public class Solution
{
    public int MissingNumber(int[] arr)
    {
        var d = (arr[^1] - arr[0]) / arr.Length;

        if (d == 0)
            return arr[0];

        for (var i = 1; i < arr.Length; i++)
        {
            if (arr[i] != arr[i - 1] + d)
                return arr[i - 1] + d;
        }

        return int.MinValue;
    }
}