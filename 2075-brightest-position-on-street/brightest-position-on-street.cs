public class Solution
{
    public int BrightestPosition(int[][] lights)
    {
        var positions = new SortedDictionary<int, int>();

        foreach (var light in lights)
        {
            var from = light[0] - light[1];
            var to = light[0] + light[1];
            positions[from] = positions.GetValueOrDefault(from) + 1;
            positions[to + 1] = positions.GetValueOrDefault(to + 1) - 1;
        }

        var resultPosition = 0;
        var resultBrightness = int.MinValue;
        var currentBrightness = 0;

        foreach (var (position, delta) in positions)
        {
            currentBrightness += delta;

            if (resultBrightness < currentBrightness)
            {
                resultBrightness = currentBrightness;
                resultPosition = position;
            }
        }

        return resultPosition;
    }
}