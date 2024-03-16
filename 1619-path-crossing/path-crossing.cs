public class Solution
{
    public bool IsPathCrossing(string path)
    {
        int x = 0;
        int y = 0;
        HashSet<(int, int)> set = new();
        
        return path
            .Select(c => c switch
            {
                'N' => (x, y = y + 1),
                'S' => (x, y = y - 1),
                'E' => (x = x + 1, y),
                'W' => (x = x - 1, y),
            })
            .Prepend((0, 0))
            .TakeWhile(p => set.Add(p))
            .Count() != path.Length + 1;
    }
}