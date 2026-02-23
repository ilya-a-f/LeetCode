public class Solution
{
    public bool HasAllCodes(string s, int k)
    {
        var total = 1 << k;
        if (s.Length < k + total - 1)
            return false;

        var counter = 0;
        var current = 0;
        var visited = new bool[total];

        for (var i = 0; i < s.Length; i++)
        {
            current <<= 1;
            current &= total - 1;
            current |= s[i] - '0';

            if (i >= k - 1 && !visited[current]
                && (visited[current] = true)
                && (counter += 1) == total)
                return true;
        }

        return false;
    }
}