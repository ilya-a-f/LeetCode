public class Solution
{
    public int[] PourWater(int[] heights, int volume, int k)
    {
        while (volume --> 0)
        {
            if (!TryMoveLeft() && !TryMoveRight())
                heights[k] += 1;
        }

        return heights;

        bool TryMoveLeft()
        {
            var level = heights[k];
            var index = k;

            for (var i = k - 1; i >= 0; i--)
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

        bool TryMoveRight()
        {
            var level = heights[k];
            var index = k;

            for (var i = k + 1; i < heights.Length; i++)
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