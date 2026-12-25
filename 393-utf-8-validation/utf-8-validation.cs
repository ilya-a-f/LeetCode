public class Solution
{
    static readonly List<int[]> patterns =
    [
        [0b0],
        [0b110, 0b10],
        [0b1110, 0b10, 0b10],
        [0b11110, 0b10, 0b10, 0b10],
    ];

    public bool ValidUtf8(int[] data)
    {
        var index = 0;

        while (index < data.Length)
        {
            var matched = patterns.Find(p => Match(p, index));
            if (matched == null)
                return false;

            index += matched.Length;
        }

        return true;

        bool Match(int[] pattern, int index)
        {           
            for (var i = 0; i < pattern.Length; i++)
            {
                if (index + i >= data.Length)
                    return false;
                
                var width = int.Log2(pattern[i] | 1) + 1;
                var shift = 8 - width;
                var bits = data[index + i] >> shift;
                if (bits != pattern[i])
                    return false;
            }

            return true;
        }
    }
}