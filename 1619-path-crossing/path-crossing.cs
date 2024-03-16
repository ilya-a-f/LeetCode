public class Solution
{
    int x = 0;
    int y = 0;

    public bool IsPathCrossing(string path) => path
        .Select(c => c switch
        {
            'N' => (x, y = y + 1),
            'S' => (x, y = y - 1),
            'E' => (x = x + 1, y),
            'W' => (x = x - 1, y),
        })
        .Prepend((0, 0))
        .GroupBy(l => l)
        .Any(g => g.Count() >= 2);
}