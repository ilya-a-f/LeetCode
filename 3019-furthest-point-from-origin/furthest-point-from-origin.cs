public class Solution
{
    public int FurthestDistanceFromOrigin(string moves)
    {
        var left = 0;
        var right = 0;

        foreach (var move in moves)
        {
            switch (move)
            {
                case 'L':
                    left += 1;
                    right -= 1;
                    break;

                case 'R':
                    left -= 1;
                    right += 1;
                    break;

                case '_':
                    left += 1;
                    right += 1;
                    break;
            }
        }

        return Math.Max(left, right);
    }
}