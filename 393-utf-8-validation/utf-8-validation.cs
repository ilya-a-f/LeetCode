public class Solution
{
    public bool ValidUtf8(int[] data)
    {
        for (var i = 0; i < data.Length; i++)
        {
            switch (data[i])
            {
                case var _ when StartsWith(data[i], 0b_0):
                    break;

                case var _ when StartsWith(data[i], 0b_110):
                    if (!StartsWithN(ref i, 0b_10, 1))
                        return false;

                    break;

                case var _ when StartsWith(data[i], 0b_1110):
                    if (!StartsWithN(ref i, 0b_10, 2))
                        return false;

                    break;

                case var _ when StartsWith(data[i], 0b_11110):
                    if (!StartsWithN(ref i, 0b_10, 3))
                        return false;

                    break;

                default:
                    return false;
            }
        }

        return true;

        bool StartsWithN(ref int index, int pattern, int n)
        {
            if (index + 1 >= data.Length)
                return false;

            for (var j = 1; j <= n; j++)
            {
                if (!StartsWith(data[index + j], pattern))
                    return false;
            }

            index += n;
            return true;
        }

        bool StartsWith(int d, int pattern)
        {
            var width = int.Log2(pattern | 1) + 1;
            var mask = (1 << width) - 1;
            var shift = 8 - width;
            return ((d >> shift) & mask) == pattern;
        }
    }
}