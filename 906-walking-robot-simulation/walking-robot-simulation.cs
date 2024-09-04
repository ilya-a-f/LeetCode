public class Solution
{
    public int RobotSim(int[] commands, int[][] obstacles)
    {
        var max = 0;
        var pos = (X: 0, Y: 0);
        var dir = (X: 0, Y: 1);
        var set = obstacles.Select(o => (o[0], o[1])).ToHashSet();

        foreach (var command in commands)
        {
            switch (command)
            {
                case -2: // turn left
                    dir = (-dir.Y, dir.X);
                    break;
                
                case -1: // turn right
                    dir = (dir.Y, -dir.X);
                    break;
                
                case var k when 1 <= k && k <= 9:
                    while (k --> 0)
                    {
                        var next = (pos.X + dir.X, pos.Y + dir.Y);
                        if (set.Contains(next))
                            break;
                        else
                            pos = next;
                    }
                    
                    max = Math.Max(max, pos.X * pos.X + pos.Y * pos.Y);
                    break;
            }
        }

        return max;
    }
}