using static System.Runtime.InteropServices.MemoryMarshal;
using Cache = System.Collections.Generic.Dictionary<int[], int>;

public class Solution
{
    public int MinTransfers(int[][] transactions)
    {
        var maxId = 0;

        foreach (var tx in transactions)
            maxId = Math.Max(maxId, Math.Max(tx[0], tx[1]));

        var balance = new int[maxId + 1];

        foreach (var tx in transactions)
        {
            var from = tx[0];
            var to    = tx[1];
            var amount = tx[2];

            balance[to] += amount;
            balance[from] -= amount;
        }

        Array.Sort(balance);
        var cache = new Cache(comparer);
        return MinTransfers(0, balance, cache);

        static int MinTransfers(int i, int[] balance, Cache cache)
        {
            if (!cache.TryGetValue(balance, out var result))
                result = int.MaxValue;
            else
                return result;

            while (i < balance.Length && balance[i] <= 0)
                i += 1;

            if (i == balance.Length)
                return 0;

            for (var j = 0; j < balance.Length; j++)
            {
                if (balance[j] < 0)
                {
                    var amount = Math.Min(balance[i], -balance[j]);
                    balance[i] -= amount;
                    balance[j] += amount;
                    var min = MinTransfers(i, balance, cache);
                    result = Math.Min(result, min + 1);
                    balance[i] += amount;
                    balance[j] -= amount;
                }
            }

            return cache[balance] = result;
        }
    }

    private static readonly IEqualityComparer<int[]> comparer =
        EqualityComparer<int[]>.Create(
            (a, b) => a.AsSpan().SequenceEqual(b),
            a =>
            {
                var hashCode = new HashCode();
                hashCode.AddBytes(Cast<int, byte>(a));
                return hashCode.ToHashCode();
            });
}