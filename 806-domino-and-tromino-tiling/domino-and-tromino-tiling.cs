public class Solution
{
    const int Modulo = 1_000_000_007;
    Dictionary<int, int> cacheFull = new() {{-1, 0}, {0, 1}};
    Dictionary<int, int> cacheHalf = new() {{-1, 0}, {0, 0}, {1, 1}};

    public int NumTilings(int n)
    {
        if (cacheFull.TryGetValue(n, out var result))
            return result;
    
        result += NumTilings(n - 1);
        result += NumTilings(n - 2);
        result %= Modulo;
        result += NumTilingsHalf(n - 2) * 2 % Modulo;
        return cacheFull[n] = result % Modulo;
    }

    private int NumTilingsHalf(int n)
    {
        //if (cacheHalf.TryGetValue(n, out var result))
          //  return result;

        if (n == -1 || n == 0)
            return 0;
        
        if (n == 1)
            return 1;
        
        var result = 0;
        result += NumTilings(n - 1);
        result += NumTilingsHalf(n - 1);
        return cacheHalf[n] = result % Modulo;
    }
}