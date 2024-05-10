public class Solution
{
    public int GetLucky(string s, int k)
    {
        var digits = Convert(s);

        while (k --> 0)
            digits = Transform(digits);

        return int.Parse(string.Concat(digits));
    }

    IEnumerable<int> Convert(IEnumerable<char> s) =>
        s.SelectMany(c => (c - 'a' + 1).ToString()).Select(c => c - '0');

    IEnumerable<int> Transform(IEnumerable<int> a) =>
        a.Sum().ToString().Select(c => c - '0');
}