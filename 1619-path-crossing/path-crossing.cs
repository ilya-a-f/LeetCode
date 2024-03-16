public class Solution
{
    int x = 0;
    int y = 0;
    HashSet<(int, int)> s = new();

    public bool IsPathCrossing(string path) => path
        .Select(p => p switch
        {
            'N' => (x, y = y + 1),
            'S' => (x, y = y - 1),
            'E' => (x = x + 1, y),
            'W' => (x = x - 1, y),
        })
        .Prepend((0, 0))
        .TakeWhile(p => s.Add(p))
        .Count() != path.Length + 1;
}