public class Solution
{
    public bool HasAllCodes(string s, int k)
    {
        var total = 1 << k;
        if (s.Length < k + total - 1)
            return false;

        var counter = 0;
        var current = 0;
        var visited = new int[total];

        for (var i = 0; i < s.Length; i++)
        {
            current <<= 1;
            current |= s[i] - '0';
            current &= total - 1;

            if (i >= k - 1 &&
                visited[current]++ == 0 &&
                ++counter == total)
                return true;
        }

        return false;
    }
}