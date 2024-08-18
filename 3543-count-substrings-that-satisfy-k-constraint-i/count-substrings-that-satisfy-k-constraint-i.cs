public class Solution
{
    public int CountKConstraintSubstrings(string s, int k)
    {
        var sum = 0;
        var res = 0;

        for (var i = 0; i < s.Length; i++, sum = 0)
        for (var j = i; j < s.Length; j++)
        {
            sum += s[j] - '0';

            if (sum <= k || sum > j - i - k)
                res += 1;
        }

        return res;
    }
}