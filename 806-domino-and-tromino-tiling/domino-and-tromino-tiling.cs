public class Solution
{
    Dictionary<int, int> cacheFull = new() {{0, 1}};
    Dictionary<int, int> cacheHalf = new() {{0, 0}, {1, 1}};
    const int Modulo = 1_000_000_007;

    public int NumTilings(int n)
    {
        if (cacheFull.TryGetValue(n, out var result))
            return result;
    
        if (n - 1 >= 0)
        {
            result += NumTilings(n - 1);
            result %= Modulo;
        }

        if (n - 2 >= 0)
        {
            result += NumTilings(n - 2);
            result %= Modulo;
        }

        if (n - 2 >= 0)
        {
            result += NumTilingsHalf(n - 2) * 2 % Modulo;
            result %= Modulo;
        }

        return cacheFull[n] = result;
    }

    int NumTilingsHalf(int n)
    {
        if (cacheHalf.TryGetValue(n, out var result))
            return result;
            
        if (n - 1 >= 0)
        {
            result += NumTilings(n - 1);
            result %= Modulo;
        }

        if (n - 1 >= 0)
        {
            result += NumTilingsHalf(n - 1);
            result %= Modulo;
        }

        return cacheHalf[n] = result;
    }
}