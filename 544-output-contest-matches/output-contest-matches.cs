public class Solution
{
    public string FindContestMatch(int n)
    {
        var matches = new string[n];

        for (var i = 1; i <= n; i++)
            matches[i - 1] = i.ToString();
        
        for (var round = 1; round <= int.Log2(n); round++)
        {
            var pairs = n >> round;

            for (var i = 0; i < pairs; i++)
            {
                var j = pairs * 2 - i - 1;
                matches[i] = $"({matches[i]},{matches[j]})";
            }
        }

        return matches[0];
    }
}