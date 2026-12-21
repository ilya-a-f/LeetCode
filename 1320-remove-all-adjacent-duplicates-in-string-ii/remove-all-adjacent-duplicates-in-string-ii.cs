public class Solution
{
    public string RemoveDuplicates(string s, int k)
    {
        var length = new List<int>();
        var result = new StringBuilder();

        for (var i = 0; i < s.Length; i++)
        {
            if (result.Length == 0 || result[^1] != s[i])
                length.Add(1);
            else
                length[^1] += 1;

            result.Append(s[i]);

            if (length[^1] == k)
            {
                length.RemoveAt(length.Count - 1);
                result.Length -= k;
            }
        }

        return result.ToString();
    }
}