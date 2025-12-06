public class Solution
{
    public int MinOperations(int n)
    {
        var result = 0;
        var arr = new int[n];

        for (var i = 0; i < n; i++)
            arr[i] = 2 * i + 1;

        var mid = arr[n / 2];

        for (var i = 0; i < n; i++)
            result += Math.Abs(arr[i] - mid);

        return result / 2;
    }
}