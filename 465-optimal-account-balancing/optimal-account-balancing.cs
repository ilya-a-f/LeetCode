using static System.Runtime.InteropServices.MemoryMarshal;
using Cache = System.Collections.Generic.Dictionary<int[], int>;

public class Solution
{
    public int MinTransfers(int[][] transactions)
    {
        var maxPersonId = int.MinValue;

        foreach (var tx in transactions)
        {
            maxPersonId = Math.Max(tx[0], maxPersonId);
            maxPersonId = Math.Max(tx[1], maxPersonId);
        }

        var balance = new int[maxPersonId + 1];

        foreach (var tx in transactions)
        {
            var from = tx[0];
            var to    = tx[1];
            var amount = tx[2];

            balance[to] += amount;
            balance[from] -= amount;
        }

        var cache = new Cache(comparer);
        cache[new int[maxPersonId + 1]] = 0;
        return MinTransfers(0, balance, cache);

        static int MinTransfers(int from, int[] balance, Cache cache)
        {
            if (!cache.TryGetValue(balance, out var result))
                result = int.MaxValue;
            else
                return result;

            while (balance[from] <= 0)
                from += 1;

            for (var to = 0; to < balance.Length; to++)
            {
                if (balance[to] < 0)
                {
                    var amount = Math.Min(balance[from], -balance[to]);

                    balance[from] -= amount;
                    balance[to] += amount;

                    var min = MinTransfers(from, balance, cache);
                    result = Math.Min(result, min + 1);

                    balance[from] += amount;
                    balance[to] -= amount;
                }
            }

            return cache[[..balance]] = result;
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