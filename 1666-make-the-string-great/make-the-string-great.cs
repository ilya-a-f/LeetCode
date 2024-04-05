public class Solution
{
    public string MakeGood(string s)
    {
        var result = new StringBuilder();

        foreach (var c in s)
        {
            if (result.Length > 0 &&
                result[^1] != c &&
                char.ToLower(result[^1]) == char.ToLower(c))
            {
                result.Remove(result.Length - 1, 1);
            }
            else
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }
}