public class Solution
{
    public int MinOperations(string s1, string s2)
    {
        if (s1.Length == 1)
            return s2[0] - s1[0];

        var result = 0;
        var buf = s1.ToCharArray();

        for (var i = 0; i < s1.Length - 1; i++)
            result += Transform(ref buf[i], ref buf[i + 1], s2[i]);

        result += Transform(ref buf[^1], ref buf[^2], s2[^1]);
        result += Transform(ref buf[^2], ref buf[^1], s2[^2]);
        return result;

        int Transform(ref char curr, ref char next, char need)
        {
            (var ops, next) = (curr, need, next) switch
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

            curr = need;
            return ops;
        }
    }
}