public class Solution
{
    public int GetLucky(string s, int k)
    {
        var digits = Convert(s);

        while (k --> 0)
            digits = Transform(digits);

        return int.Parse(string.Concat(digits));
    }

    IEnumerable<char> Convert(IEnumerable<char> s) =>
        string.Concat(s.Select(c => c - 'a' + 1));

    IEnumerable<char> Transform(IEnumerable<char> s) =>
        s.Sum(c => c - '0').ToString();
}