public class Solution
{
    public bool RotateString(string s, string goal)
    {
        if (s.Length != goal.Length)
            return false;

        for (var r = 0; r < s.Length; r++)
        for (var i = 0; i < s.Length; i++)
        {
            if (s[(i + r) % s.Length] != goal[i])
                break;

            if (i + 1 == goal.Length)
                return true;
        }

        return false;
    }
}