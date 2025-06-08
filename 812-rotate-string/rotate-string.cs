public class Solution
{
    public bool RotateString(string s, string goal)
    {
        if (s.Length != goal.Length)
            return false;

        for (var i = 0; i < s.Length; i++)
        for (var j = 0; j < s.Length; j++)
        {
            if (s[(i + j) % s.Length] != goal[j])
                break;
            
            if (j + 1 == s.Length)
                return true;
        }

        return false;
    }
}