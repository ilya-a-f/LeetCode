public class Solution
{
    public string AddSpaces(string s, int[] spaces)
    {
        var added = 0;
        var result = new StringBuilder();

        for (int i = 0, j = 0; i < s.Length; i++)
        {
            if (j < spaces.Length && spaces[j] == i + added)
            {
                result.Append(' ');
                j += 1;
            }
            
            result.Append(s[i]);
        }

        return result.ToString();
    }
}