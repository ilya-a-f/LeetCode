public class Solution
{
    public int MinOperations(int n)
    {
        var result = 0;
        var arr = new int[n];
        var mid = n + 1;

        for (var i = 0; i < n; i++)
            arr[i] = 2 * i + 1;

        for (var i = 0; i < n; i++)
            result += Math.Abs(arr[i] - mid);

        return result / 2;
    }
}