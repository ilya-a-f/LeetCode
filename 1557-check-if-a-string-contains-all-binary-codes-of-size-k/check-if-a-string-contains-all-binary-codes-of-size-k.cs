public class Solution
{
    public bool HasAllCodes(string s, int k)
    {
        var total = 1 << k;
        if (s.Length < k + total - 1)
            return false;

        var visited = new int[total];
        var current = 0;
        var count = 0;

        for (var i = 0; i < s.Length; i++)
        {
            current <<= 1;
            current |= s[i] - '0';
            current &= total - 1;

            if (i >= k - 1 &&
                visited[current]++ == 0 &&
                ++count == total)
                return true;
        }

        return false;
    }
}