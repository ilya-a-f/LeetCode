public class Solution
{
    const int Left = -1;
    const int Right = +1;

    public int[] PourWater(int[] heights, int volume, int k)
    {
        while (volume --> 0)
        {
            if (TryMove(Left, out var i))
                heights[i] += 1;
            else if (TryMove(Right, out var j))
                heights[j] += 1;
            else
                heights[k] += 1;
        }

        return heights;

        bool TryMove(int step, out int index)
        {
            index = k;

            for (var i = k + step; i >= 0 && i < heights.Length; i += step)
            {
                if (heights[i] > heights[index])
                    break;

                if (heights[i] < heights[index])
                    index = i;
            }

            return index != k;
        }
    }
}