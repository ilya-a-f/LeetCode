public class Solution
{
    public bool ValidUtf8(int[] data)
    {
        return IsValid(data).All(valid => valid);

        IEnumerable<bool> IsValid(int[] data)
        {
            for (var i = 0; i < data.Length; i++)
            {
                switch (data[i])
                {
                    case var _ when StartsWith(data[i], 0b_0):
                        yield return true;
                        break;

                    case var _ when StartsWith(data[i], 0b_110):
                        yield return true;

                        if (i + 1 >= data.Length)
                            yield return false;
                        
                        for (var j = 1; j <= 1; j++)
                            yield return StartsWith(data[i + j], 0b_10);

                        i += 1;
                        break;

                    case var _ when StartsWith(data[i], 0b_1110):
                        yield return true;

                        if (i + 2 >= data.Length)
                            yield return false;

                        for (var j = 1; j <= 2; j++)
                            yield return StartsWith(data[i + j], 0b_10);

                        i += 2;
                        break;

                    case var _ when StartsWith(data[i], 0b_11110):
                        yield return true;

                        if (i + 3 >= data.Length)
                            yield return false;

                        for (var j = 1; j <= 3; j++)
                            yield return StartsWith(data[i + j], 0b_10);

                        i += 3;
                        break;

                    default:
                        yield return false;
                        break;
                }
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
}