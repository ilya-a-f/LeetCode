public class Solution
{
    static readonly List<int[]> patterns =
    [
        [0b_0],
        [0b_110, 0b_10],
        [0b_1110, 0b_10, 0b_10],
        [0b_11110, 0b_10, 0b_10, 0b_10],
    ];

    public bool ValidUtf8(int[] data)
    {
        var index = 0;

        while (index < data.Length)        
        {
            var matched = patterns.Find(p => Match(p, index));
            if (matched != null)
                index += matched.Length;
            else
                return false;
        }

        return true;

        bool Match(int[] p, int index)
        {
            if (!StartsWith(index, p[0]))
                return false;
            
            for (var i = 1; i < p.Length; i++)
            {
                if (index + i >= data.Length)
                    return false;

                if (!StartsWith(index + i, p[i]))
                    return false;
            }

            return true;
        }

        bool StartsWith(int index, int pattern)
        {
            var width = int.Log2(pattern | 1) + 1;
            var shift = 8 - width;
            var bits = data[index] >> shift;
            return bits == pattern;
        }
    }
}