public class Solution
{
    public IList<string> LetterCasePermutation(string s)
    {
        var result = new List<string>();
        result.Add(string.Empty);

        foreach (var c in s)
        {
            result = result.SelectMany(res =>
            {
                if (!char.IsLetter(c))
                    return new[] { res + c };
                else
                    return new[] { res + char.ToLower(c), res + char.ToUpper(c) };
            }).ToList();
        }

        return result;
    }
}