public class Solution
{
    static List<int> Squares = new();

    static Solution()
    {
        for (var i = 1; i * i <= 100_000; i++)
            Squares.Add(i * i);
    }

    public bool WinnerSquareGame(int n)
    {
        var cache = new Dictionary<int, bool>();
        return CanWin(n);

        bool CanWin(int n)
        {
            if (n == 0)
                return false;

            if (cache.TryGetValue(n, out var result))
                return result;

            foreach (var square in Squares)
            {
                if (square > n)
                    break;

                if (!CanWin(n - square))
                    return cache[n] = true;
            }

            return cache[n] = false;
        }
    }
}