public class Solution
{
    public IList<string> LetterCasePermutation(string s)
    {
        var result = new List<string>();
        result.Add(string.Empty);

        foreach (var c in s)
        {
            result = result
                .SelectMany(res =>
                    char.IsLetter(c) ?
                        new[] { res + char.ToLower(c), res + char.ToUpper(c) } :
                        new[] { res + c })
                .ToList();
        }

        return result;
    }
}