using static System.Runtime.InteropServices.MemoryMarshal;

public class Solution
{
    static readonly IEqualityComparer<(int[], int[])> comparer =
        EqualityComparer<(int[] Pos, int[] Neg)>.Create(
            (a, b) =>
                a.Pos.AsSpan().SequenceEqual(b.Pos) &&
                a.Neg.AsSpan().SequenceEqual(b.Neg),
            a =>
            {
                var hashCode = new HashCode();
                hashCode.AddBytes(Cast<int, byte>(a.Pos));
                hashCode.AddBytes(Cast<int, byte>(a.Neg));
                return hashCode.ToHashCode();
            });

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

        var disbalance = balance.Where(int.IsPositive).Sum();
        var balancePos = balance.Where(int.IsPositive).ToArray();
        var balanceNeg = balance.Where(int.IsNegative).ToArray();
        var cache = new Dictionary<(int[], int[]), int>(comparer);
        return MinTransfers(balancePos, balanceNeg, disbalance);

        int MinTransfers(int[] balancePos, int[] balanceNeg, int disbalance)
        {
            if (disbalance == 0)
                return 0;

            var key = (balancePos, balanceNeg);
            if (cache.TryGetValue(key, out var result))
                return result;

            var min = int.MaxValue;

            for (var i = 0; i < balancePos.Length; i++)
            {
                if (balancePos[i] == 0)
                    continue;

                for (var j = 0; j < balanceNeg.Length; j++)
                {
                    if (balanceNeg[j] == 0)
                        continue;

                    var amount = Math.Min(balancePos[i], -balanceNeg[j]);
                    balancePos[i] -= amount;
                    balanceNeg[j] += amount;

                    var cand = MinTransfers(
                        balancePos, balanceNeg,
                        disbalance - amount);

                    min = Math.Min(min, cand);
                    balancePos[i] += amount;
                    balanceNeg[j] -= amount;
                }
            }

            key = (balancePos.ToArray(), balanceNeg.ToArray());
            return cache[key] = min + 1;
        }
    }
}