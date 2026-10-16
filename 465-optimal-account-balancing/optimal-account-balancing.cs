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

        // OPT: track how many balances are nonzero so we can cheaply
        // compute a branch-and-bound lower bound without rescanning the array.
        var nonZeroCount = 0;
        foreach (var b in balance)
            if (b != 0)
                nonZeroCount++;

        var cache = new Cache(comparer);
        return MinTransfers(0, balance, cache, nonZeroCount);

        static int MinTransfers(int i, int[] balance, Cache cache, int nonZeroCount)
        {
            if (!cache.TryGetValue(balance, out var result))
                result = int.MaxValue;
            else
                return result;

            while (i < balance.Length && balance[i] <= 0)
                i += 1;

            if (i == balance.Length)
                return 0;

            // OPT: two passes — pass 0 only tries "exact match" pairs
            // (balance[j] == -balance[i]), which fully settle two accounts
            // in a single move. Trying these first tightens `result` early,
            // making the lower-bound check below prune more branches in pass 1.
            for (var pass = 0; pass < 2; pass++)
            {
                for (var j = 0; j < i; j++)
                {
                    if (balance[j] >= 0)
                        continue;

                    var isExact = balance[j] == -balance[i];
                    if (pass == 0 && !isExact) continue;
                    if (pass == 1 && isExact) continue;

                    var amount = Math.Min(balance[i], -balance[j]);

                    // OPT: derive the post-move nonzero count in O(1)
                    // instead of rescanning the whole array.
                    var iZero = amount == balance[i];
                    var jZero = amount == -balance[j];
                    var newNonZeroCount = nonZeroCount - (iZero ? 1 : 0) - (jZero ? 1 : 0);

                    // OPT: branch-and-bound. Each transaction can zero out at most
                    // 2 accounts, so settling `newNonZeroCount` accounts needs at
                    // least ceil(newNonZeroCount / 2) more transactions, plus this
                    // one. If that can't beat the current best, skip recursing.
                    var lowerBound = 1 + (newNonZeroCount + 1) / 2;
                    if (lowerBound >= result)
                        continue;

                    balance[i] -= amount;
                    balance[j] += amount;
                    var min = MinTransfers(i, balance, cache, newNonZeroCount);
                    result = Math.Min(result, min + 1);
                    balance[i] += amount;
                    balance[j] -= amount;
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