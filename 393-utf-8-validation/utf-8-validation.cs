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
            var matched = patterns.Find(p => Match(index, p));
            if (matched == null)
                return false;

            index += matched.Length;
        }

        return true;

        bool Match(int index, int[] pattern)
        {
            if (index + pattern.Length > data.Length)
                return false;

            for (var i = 0; i < pattern.Length; i++)
            {
                var shift = 7 - int.Log2(pattern[i] | 1);
                if (data[index + i] >> shift != pattern[i])
                    return false;
            }

            return true;
        }
    }
}