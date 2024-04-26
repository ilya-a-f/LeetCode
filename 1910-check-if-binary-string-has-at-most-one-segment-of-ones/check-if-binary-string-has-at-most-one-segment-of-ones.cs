public class Solution
{
    public bool CheckOnesSegment(string s)
    {
        char? prev = null;

        foreach (var c in s)
        {
            if (prev == '0' && c == '1')
                return false;

            prev = c;
        }

        return true;
    }
}