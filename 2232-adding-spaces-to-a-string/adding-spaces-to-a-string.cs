public class Solution
{
    public string AddSpaces(string s, int[] spaces)
    {
        var capacity = s.Length + spaces.Length;
        var result = new StringBuilder(capacity);

        for (int i = 0, j = 0; i < s.Length; i++)
        {
            if (j < spaces.Length && spaces[j] == i)
            {
                result.Append(' ');
                j += 1;
            }
            
            result.Append(s[i]);
        }

        return result.ToString();
    }
}