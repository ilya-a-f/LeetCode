public class Solution
{
    public int LargestInteger(int n, int s)
    {
        var result = 0;

        for (var i = 0; i < n; i++)
        {
            var digit = Math.Min(s, 9);
            result = result * 10 + digit;
            s -= digit;
        }

        return s == 0 ? result : -1;
    }
}