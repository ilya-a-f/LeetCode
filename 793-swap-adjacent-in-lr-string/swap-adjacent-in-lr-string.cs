public class Solution
{
    public bool CanTransform(string start, string result)
    {
        var n = start.Length;

        for (int i = 0, j = 0; i < n || j < n; i++, j++)
        {
            while (i < n && start[i] == 'X')
                i += 1;

            while (j < n && result[j] == 'X')
                j += 1;

            if (i == n || j == n)
                return i == n && j == n;

            if (start[i] == 'L' && i < j ||
                start[i] == 'R' && i > j ||
                start[i] != result[j])
                return false;
        }

        return true;
    }
}