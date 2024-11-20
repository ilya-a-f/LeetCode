public class Solution
{
    public IList<string> ValidStrings(int n) => Generate(n).ToList();

    private IEnumerable<string> Generate(int n)
    {
        if (n == 0)
        {
            yield return string.Empty;
            yield break;
        }

        foreach (var str in ValidStrings(n - 1))
        {
            yield return str + '1';

            if (str.Length == 0 || str[^1] == '1')
                yield return str + '0';
        }
    }
}