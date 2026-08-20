public class Solution
{
    public int MinOperations(string s1, string s2)
    {
        if (s1.Length == 1)
            return s2[0] - s1[0];

        var curr = s1[0];
        var operations = 0;

        for (var i = 0; i < s1.Length - 1; i++)
            operations += Transform(ref curr, s2[i], s1[i + 1]);

        // fix possible discrepancy in last two positions
        operations += Transform(ref curr, s2[^1], s2[^2]);
        operations += Transform(ref curr, s2[^2], s2[^1]);
        return operations;
    }

    // calculates the operations needed to transform
    // 'curr' to 'target' using 'neighbor' if needed
    int Transform(ref char curr, char target, char neighbor)
    {
        var (ops, next) = (curr, target, neighbor) switch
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

        curr = next;
        return ops;
    }
}