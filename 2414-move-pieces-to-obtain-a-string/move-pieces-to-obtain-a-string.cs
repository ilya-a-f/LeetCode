public class Solution
{
    public bool CanChange(string start, string target)
    {
        var s = 0;
        var t = 0;
        var n = start.Length;

        for (; s < n || t < n; s++, t++)
        {
            while (s < n && start[s] == '_')
                s += 1;

            while (t < n && target[t] == '_')
                t += 1;

            if (s == n || t == n)
                break;

            if (start[s] != target[t])
                return false;

            if (start[s] == 'L' && s < t)
                return false;

            if (start[s] == 'R' && s > t)
                return false;
        }

        return s == n && t == n;
    }
}