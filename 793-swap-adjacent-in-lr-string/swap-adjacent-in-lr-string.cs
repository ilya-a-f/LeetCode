public class Solution
{
    public bool CanTransform(string start, string result)
    {
        var len = start.Length;

        for (int i = 0, j = 0; i < len || j < len; i++, j++)
        {
            while (i < len && start[i] == 'X')
                i += 1;

            while (j < len && result[j] == 'X')
                j += 1;
            
            if (len == i || j == len)
                return i == j;
            
            if (start[i] != result[j])
                return false;
            
            if (start[i] == 'L' && i < j)
                return false;
            
            if (start[i] == 'R' && i > j)
                return false;
        }

        return true;
    }
}