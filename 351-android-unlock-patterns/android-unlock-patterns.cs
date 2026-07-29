public class Solution
{
    public int NumberOfPatterns(int m, int n)
    {
        if (m > n)
            return 0;

        var result = 0;
        var current = new HashSet<int>();
        Generate(index: 0, prev: 0);
        return result;

        void Generate(int index, int prev)
        {
            if (index >= m)
                result += 1;

            if (index == n)
                return;

            for (var i = 1; i <= 9; i++)
            {
                if (current.Contains(i))
                    continue;
                
                if (!IsValid(i, prev) || !IsValid(prev, i))
                    continue;
                
                current.Add(i);
                Generate(index + 1, i);
                current.Remove(i);
            }
        }

        bool IsValid(int curr, int prev) => (prev, curr) switch
        {
            (1, 3) => current.Contains(2),
            (4, 6) => current.Contains(5),
            (7, 9) => current.Contains(8),

            (1, 7) => current.Contains(4),
            (2, 8) => current.Contains(5),
            (3, 9) => current.Contains(6),

            (1, 9) => current.Contains(5),
            (3, 7) => current.Contains(5),
            _ => true,
        };
    }
}