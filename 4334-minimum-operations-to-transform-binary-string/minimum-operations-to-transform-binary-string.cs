public class Solution
{
    public int MinOperations(string s1, string s2)
    {
        if (s1.Length == 1)
            return s2[0] - s1[0];

        var result = 0;
        var curr = s1[0];

        for (var i = 0; i < s1.Length - 1; i++)
            Transform(ref curr, ref result, s2[i], s1[i + 1]); // result now passed explicitly instead of captured

        // fix last two positions
        Transform(ref curr, ref result, s2[^1], s2[^2]);
        Transform(ref curr, ref result, s2[^2], s2[^1]);
        return result;

        // marking the local function 'static' prevents the compiler from generating
        // a heap-allocated display class to capture 'result', saving an allocation per call
        static void Transform(ref char curr, ref int result, char target, char next)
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