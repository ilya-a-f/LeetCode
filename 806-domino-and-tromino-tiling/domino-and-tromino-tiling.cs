public class Solution
{
    const int Modulo = 1_000_000_007;
    Dictionary<int, int> cacheFull = new() {{0, 1}};
    Dictionary<int, int> cacheHalf = new() {{0, 0}, {1, 1}};

    public int NumTilings(int n)
    {
        if (n < 0)
            return 0;

        if (cacheFull.TryGetValue(n, out var result))
            return result;
    
        if (n >= 1)
        {
            result += NumTilings(n - 1);
            result %= Modulo;
        }

        if (n >= 2)
        {
            result += NumTilings(n - 2);
            result %= Modulo;
        }

        if (n >= 2)
        {
            result += NumTilingsHalf(n - 2) * 2 % Modulo;
            result %= Modulo;
        }

        return cacheFull[n] = result;
    }

    private int NumTilingsHalf(int n)
    {
        if (n < 0)
            return 0;

        if (cacheHalf.TryGetValue(n, out var result))
            return result;

        result += NumTilings(n - 1);
        result %= Modulo;

        result += NumTilingsHalf(n - 1);
        result %= Modulo;

        return cacheHalf[n] = result;
    }
}