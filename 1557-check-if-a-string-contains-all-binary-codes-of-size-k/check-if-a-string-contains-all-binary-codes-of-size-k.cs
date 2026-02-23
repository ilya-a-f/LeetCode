public class Solution
{
    public bool HasAllCodes(string s, int k)
    {
        var total = 1 << k;
        var visited = new int[total];
        var current = 0;
        var count = 0;

        for (var i = 0; i < s.Length; i++)
        {
            current <<= 1;
            current |= s[i] - '0';
            current &= (1 << k) - 1;
            
            if (i >= k - 1 &&
                visited[current]++ == 0 &&
                ++count == total)
                return true;
        }

        return false;
    }
}