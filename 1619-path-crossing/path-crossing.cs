public class Solution
{
    int x = 0;
    int y = 0;
    HashSet<(int, int)> s = new();

    public bool IsPathCrossing(string path) => path
        .Select(p => p switch
        {
            'N' => (x, ++y),
            'S' => (x, --y),
            'E' => (++x, y),
            'W' => (--x, y),
        })
        .Prepend((0, 0))
        .TakeWhile(p => s.Add(p))
        .Count() - 1 != path.Length;
}