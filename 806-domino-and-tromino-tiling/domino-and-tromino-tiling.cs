public class Solution
{
    const int MaxN = 1000;
    const int Modulo = 1_000_000_007;

    record struct Entry(int Full, int Half);
    static Entry[] cache = new Entry[MaxN + 1];
    static int Full(int i) => i >= 0 ? cache[i].Full : 0;
    static int Half(int i) => i >= 0 ? cache[i].Half : 0;

    public int NumTilings(int n) => Full(n);

    static Solution()
    {
        cache[0] = new Entry(1, 0);

        for (var i = 1; i <= MaxN; i++)
        {
            cache[i].Full += Full(i - 1);
            cache[i].Full += Full(i - 2);
            cache[i].Full %= Modulo;

            cache[i].Full += Half(i - 2) * 2 % Modulo;
            cache[i].Full %= Modulo;

            cache[i].Half += Full(i - 1);
            cache[i].Half += Half(i - 1);
            cache[i].Half %= Modulo;
        }
    }
}