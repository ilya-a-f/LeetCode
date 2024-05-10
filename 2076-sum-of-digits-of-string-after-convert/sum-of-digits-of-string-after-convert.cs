public class Solution
{
    public int GetLucky(string s, int k)
    {
        IEnumerable<int> Convert(string s) =>
            s.SelectMany(c => (c - 'a' + 1).ToString()).Select(c => c - '0');

        IEnumerable<int> Transform(IEnumerable<int> a) => a.Sum().ToString().Select(c => c - '0');

        var ints = Convert(s);

        while (--k >= 0)
            ints = Transform(ints);

        return int.Parse(string.Concat(ints));
    }
}