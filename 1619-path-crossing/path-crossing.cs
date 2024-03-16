public class Solution
{
    record Location(int x, int y);

    public bool IsPathCrossing(string path)
    {
        var p = new Location(0, 0);
        var set = new HashSet<Location>() { p };

        foreach (var m in path)
        {
            var n = m switch 
            {
                'N' => p with { y = p.y + 1 },
                'S' => p with { y = p.y - 1 },
                'E' => p with { x = p.x + 1 },
                'W' => p with { x = p.x - 1 },
            };

            if (!set.Add(p = n))
            {
                return true;
            }
        }

        return false;
    }
}