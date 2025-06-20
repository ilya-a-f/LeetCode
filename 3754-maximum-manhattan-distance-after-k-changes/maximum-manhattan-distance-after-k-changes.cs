public class Solution
{
    public int MaxDistance(string s, int k)
    {
        var (x, y, dist) = (0, 0, 0);
        var wasted = 0;
        var result = 0;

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
            wasted += Math.Max(0, dist - curr);
            var max = curr + Math.Min(k, wasted) * 2;
            result = Math.Max(result, max);
            dist = curr;
        }
        
        return result;
    }
}