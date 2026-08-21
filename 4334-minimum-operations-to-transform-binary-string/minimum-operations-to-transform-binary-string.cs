public class Solution
{
    public int MinOperations(string s1, string s2)
    {
        if (s1.Length == 1)
            return s2[0] - s1[0];

        var curr = s1[0];
        var operations = 0;

        for (var i = 0; i < s1.Length; i++)
        {
            var next = i + 1 < s1.Length ? s1[i + 1] : '0';
            operations += Transform(ref curr, s2[i], next);
        }

        return operations;
    }

    int Transform(ref char curr, char target, char next)
    {
        (curr, var ops) = (curr, target, next) switch
        {
            ('0', '0', '0') => ('0', +0),
            ('0', '0', '1') => ('1', +0),
            ('0', '1', '0') => ('0', +1),
            ('0', '1', '1') => ('1', +1),
            ('1', '0', '0') => ('0', +2),
            ('1', '0', '1') => ('0', +1),
            ('1', '1', '0') => ('0', +0),
            ('1', '1', '1') => ('1', +0),
        };

        return ops;
    }
}