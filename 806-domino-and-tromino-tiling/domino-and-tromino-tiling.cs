public class Solution
{
    const int MaxN = 1000;
    const int Modulo = 1_000_000_007;

    record struct Entry(int Full, int Half);
    static Entry[] cache = new Entry[MaxN + 1];
    static Entry Get(int i) => i >= 0 ? cache[i] : default;

    static Solution()
    {
        cache[0] = new Entry(1, 0);

        for (var i = 1; i <= MaxN; i++)
        {
            cache[i].Full += Get(i - 1).Full;
            cache[i].Full %= Modulo;
            cache[i].Full += Get(i - 2).Full;
            cache[i].Full %= Modulo;
            cache[i].Full += Get(i - 2).Half * 2 % Modulo;
            cache[i].Full %= Modulo;

            cache[i].Half += Get(i - 1).Full;
            cache[i].Half %= Modulo;
            cache[i].Half += Get(i - 1).Half;
            cache[i].Half %= Modulo;
        }
    }

    public int NumTilings(int n) => Get(n).Full;
}