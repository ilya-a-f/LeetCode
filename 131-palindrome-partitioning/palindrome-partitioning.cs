public class Solution
{
    public IList<IList<string>> Partition(string s)
    {
        return Search(string.Empty, s, Enumerable.Empty<string>()).ToList();
    }

    private static IEnumerable<IList<string>> Search(
        string substring, IEnumerable<char> restChars, IEnumerable<string> substrings)
    {
        if (!restChars.Any())
        {
            if (substring == string.Empty)
            {
                yield return substrings.ToArray();
            }

            yield break;
        }

        substring += restChars.First();
        var result1 = Search(substring, restChars.Skip(1), substrings);        
        var result2 = Search(string.Empty, restChars.Skip(1), substrings.Append(substring));

        if (IsPalindrome(substring))
        {
            result1 = result1.Concat(result2);
        }

        foreach (var seq in result1)
        {
            yield return seq;
        }
    }

    private static bool IsPalindrome(string c) => c != null && c.SequenceEqual(c.Reverse());
}