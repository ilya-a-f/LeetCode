public class Solution
{
    public int GetLucky(string s, int k)
    {
        // convert
        var digits = string.Concat(s.Select(c => c - 'a' + 1));

        // transform
        while (k --> 0)
            digits = digits.Sum(c => c - '0').ToString();

        return int.Parse(digits);
    }
}