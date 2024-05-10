public class Solution
{
    public int GetLucky(string s, int k)
    {
        var digits = Convert(s);

        while (k --> 0)
            digits = Transform(digits);

        return int.Parse(string.Concat(digits));
    }

    string Convert(string s) =>
        string.Concat(s.Select(c => c - 'a' + 1));

    string Transform(string s) =>
        s.Sum(c => c - '0').ToString();
}