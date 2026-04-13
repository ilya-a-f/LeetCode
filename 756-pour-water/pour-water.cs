public class Solution
{
    const int Left = -1;
    const int Right = +1;

    public int[] PourWater(int[] heights, int volume, int k)
    {
        var result = heights[..];

        while (volume --> 0)
        {
            if (TryMove(Left, out var i))
                result[i] += 1;
            else if (TryMove(Right, out var j))
                result[j] += 1;
            else
                result[k] += 1;
        }

        return result;

        bool TryMove(int step, out int index)
        {
            index = k;

            for (var i = k + step; i >= 0 && i < result.Length; i += step)
            {
                if (result[i] > result[index])
                    break;

                if (result[i] < result[index])
                    index = i;
            }

            return index != k;
        }
    }
}