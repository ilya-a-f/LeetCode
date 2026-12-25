public class Solution
{
    static readonly int[][] patterns =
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
            int[] pattern = null;

            foreach (var p in patterns)
            {
                if (Match(data, index, p))
                {
                    pattern = p;
                    break;
                }
            }

            if (pattern != null)
                index += pattern.Length;
            else
                return false;
        }

        return true;
    }

    static bool Match(int[] data, int index, int[] pattern)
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