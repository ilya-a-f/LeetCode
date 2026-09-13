public class Solution
{
    public int BrightestPosition(int[][] lights)
    {
        var positions = new SortedDictionary<int, int>();

        foreach (var light in lights)
        {
            var beg = light[0] - light[1];
            var end = light[0] + light[1] + 1;
            positions[beg] = positions.GetValueOrDefault(beg) + 1;
            positions[end] = positions.GetValueOrDefault(end) - 1;
        }

        var (resPos, resBright, curBright) = (0, 0, 0);

        foreach (var (curPos, deltaBright) in positions)
        {
            curBright += deltaBright;

            if (resBright < curBright)
            {
                resBright = curBright;
                resPos = curPos;
            }
        }

        return resPos;
    }
}