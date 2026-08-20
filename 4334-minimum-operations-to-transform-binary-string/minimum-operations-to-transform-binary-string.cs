public class Solution
{
    public int MinOperations(string s1, string s2)
    {
        if (s1.Length == 1)
            return s2[0] - s1[0];

        var result = 0;
        var curr = s1[0];

        for (var i = 0; i < s1.Length - 1; i++)
            curr = Transform(curr, s2[i], s1[i + 1]);

        var prev = s2[^2];
        prev = Transform(curr, s2[^1], prev);
        curr = Transform(prev, s2[^2], curr);
        return result;

        char Transform(char curr, char need, char next)
        {
            var (ops, res) = (curr, need, next) switch
            {
                ('0', '0', '0') => (+0, '0'),
                ('0', '0', '1') => (+0, '1'),
                ('0', '1', '0') => (+1, '0'),
                ('0', '1', '1') => (+1, '1'),
                ('1', '0', '0') => (+2, '0'),
                ('1', '0', '1') => (+1, '0'),
                ('1', '1', '0') => (+0, '0'),
                ('1', '1', '1') => (+0, '1'),
            };

            result += ops;
            return res;
        }
    }
}