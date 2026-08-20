public class Solution
{
    public int MinOperations(string s1, string s2)
    {
        if (s1.Length == 1)
            return s2[0] - s1[0];

        var result = 0;
        var curr = s1[0];

        for (var i = 0; i < s1.Length - 1; i++)
            Transform(ref curr, s2[i], s1[i + 1]);

        // fix last two positions
        Transform(ref curr, s2[^1], s2[^2]);
        Transform(ref curr, s2[^2], s2[^1]);
        return result;

        void Transform(ref char curr, char target, char next)
        {
            var (ops, newNext) = (curr, target, next) switch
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

            curr = newNext;
            result += ops;
        }
    }
}