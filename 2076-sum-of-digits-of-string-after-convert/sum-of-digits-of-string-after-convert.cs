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
        s.SelectMany(c => (c - 'a' + 1).ToString());

    IEnumerable<char> Transform(IEnumerable<char> a) =>
        a.Select(c => c - '0').Sum().ToString();
}