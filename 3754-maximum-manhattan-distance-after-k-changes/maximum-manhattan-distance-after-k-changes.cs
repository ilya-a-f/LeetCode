public class Solution
{
    public int MaxDistance(string s, int k)
    {
        var result = 0;
        var (x, y, dist) = (0, 0, 0);
        var wasted = 0;
        var maxDist = 0;

        foreach (var c in s)
        {
            (x, y) = c switch
            {
                'N' => (x, y + 1),
                'S' => (x, y - 1),
                'E' => (x + 1, y),
                'W' => (x - 1, y),
            };

            var curr = Math.Abs(x) + Math.Abs(y);
            if (curr < dist)
                wasted += 1;
            
            dist = curr;
            maxDist = Math.Max(maxDist, dist + Math.Min(k, wasted) * 2);
        }
        
        return maxDist;
    }
}