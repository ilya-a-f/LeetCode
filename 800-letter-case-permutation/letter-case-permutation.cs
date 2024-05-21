public class Solution
{
    public IList<string> LetterCasePermutation(string s)
    {
        var result = new List<string>([string.Empty]);

        foreach (var c in s)
        {
            result = result
                .SelectMany(r =>
                    char.IsLetter(c) ?
                        new[] { r + char.ToLower(c), r + char.ToUpper(c) } :
                        new[] { r + c })
                .ToList();
        }

        return result;
    }
}