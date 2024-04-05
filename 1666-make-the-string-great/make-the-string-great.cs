public class Solution
{
    public string MakeGood(string s)
    {
        var result = new List<char>();

        foreach (var c in s)
        {
            if (result.Count > 0 &&
                result[^1] != c &&
                char.ToLower(result[^1]) == char.ToLower(c))
            {
                result.RemoveAt(result.Count - 1);
            }
            else
            {
                result.Add(c);
            }
        }

        return string.Concat(result);
    }
}