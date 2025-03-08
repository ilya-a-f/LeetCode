public class Solution
{
    public bool CanTransform(string start, string result)
    {
        for (int i = 0, j = 0; i < start.Length || j < result.Length; i++, j++)
        {
            while (i < start.Length && start[i] == 'X')
                i += 1;

            while (j < result.Length && result[j] == 'X')
                j += 1;

            if (i == start.Length || j == result.Length)
                return i == start.Length && j == result.Length;

            if (start[i] != result[j] ||
                start[i] == 'L' && i < j ||
                start[i] == 'R' && i > j)
                return false;
        }

        return true;
    }
}