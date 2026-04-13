public class Solution
{
    public int[] PourWater(int[] heights, int volume, int k)
    {
        while (volume --> 0)
        {
            if (!TryMove(-1) && !TryMove(+1))
                heights[k] += 1;
        }

        return heights;

        bool TryMove(int step)
        {
            var level = heights[k];
            var index = k;

            for (var i = k + step; i >= 0 && i < heights.Length; i += step)
            {
                if (heights[i] > level)
                    break;
                
                if (heights[i] < level)
                    (level, index) = (heights[i], i);
            }

            if (index == k)
                return false;

            heights[index] += 1;
            return true;
        }
    }
}