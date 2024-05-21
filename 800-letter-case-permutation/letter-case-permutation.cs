public class Solution
{
    public IList<string> LetterCasePermutation(string s)
    {
        var result = new List<StringBuilder>();
        result.Add(new StringBuilder());

        foreach (var c in s)
        foreach (var r in result.ToList())
        {
            if (!char.IsLetter(c))
                r.Append(c);
            else
            {
                var b = new StringBuilder();
                b.Append(r);
                b.Append(char.ToLower(c));
                result.Add(b);

                r.Append(char.ToUpper(c));
            }
        }

        return result.Select(b => b.ToString()).ToList();
    }
}