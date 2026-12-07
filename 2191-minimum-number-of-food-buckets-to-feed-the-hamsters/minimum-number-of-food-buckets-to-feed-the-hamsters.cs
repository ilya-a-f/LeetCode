public class Solution
{
    const char Empty = '.';
    const char Hamster = 'H';

    public int MinimumBuckets(string hamsters)
    {
        var result = 0;
        var n = hamsters.Length;
        var foodIndex = int.MinValue;

        for (var i = 0; i < n; i++)
        {
            if (hamsters[i] == Hamster && foodIndex != i - 1)
            {
                if (i + 1 < n && hamsters[i + 1] == Empty)
                {
                    foodIndex = i + 1;
                    result += 1;
                    continue;
                }

                if (i - 1 >= 0 && hamsters[i - 1] == Empty)
                {
                    foodIndex = i - 1;
                    result += 1;
                    continue;
                }

                return -1;
            }
        }

        return result;
    }
}