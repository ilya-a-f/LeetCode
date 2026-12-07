public class Solution
{
    const char Food = 'F';
    const char Empty = '.';
    const char Hamster = 'H';

    public int MinimumBuckets(string hamsters)
    {
        var result = 0;
        var n = hamsters.Length;
        var buffer = hamsters.ToCharArray();

        for (var i = 0; i < buffer.Length; i++)
        {
            if (buffer[i] != Hamster)
                continue;

            if (i > 0 && buffer[i - 1] == Food)
                continue;
            
            if (i + 1 < n && buffer[i + 1] == Empty)
            {
                buffer[i + 1] = Food;
                result += 1;
                continue;
            }

            if (i > 0 && buffer[i - 1] == Empty)
            {
                buffer[i - 1] = Food;
                result += 1;
                continue;
            }

            return -1;
        }

        return result;
    }
}