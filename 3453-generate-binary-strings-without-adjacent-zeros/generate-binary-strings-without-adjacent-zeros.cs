public class Solution
{
    public IList<string> ValidStrings(int n) => Generate(n).ToList();

    private IEnumerable<string> Generate(int n)
    {
        if (n == 0)
            return [string.Empty];

        var result = new List<string>();

        foreach (var str in ValidStrings(n - 1))
        {
            result.Add(str + '1');

            if (str.Length == 0 || str[^1] == '1')
                result.Add(str + '0');
        }

        return result;
    }
}