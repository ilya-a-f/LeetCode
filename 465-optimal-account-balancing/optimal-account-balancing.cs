using System.Runtime.InteropServices;

public class Solution
{
    static readonly IEqualityComparer<int[]> comparer =
	    EqualityComparer<int[]>.Create(
		    (a, b) => a.AsSpan().SequenceEqual(b),
		    a =>
            {
                var hashCode = new HashCode();
                hashCode.AddBytes(MemoryMarshal.Cast<int, byte>(a));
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

        var cache = new Dictionary<int[], int>(comparer);
        return MinTransfers(balance);

        int MinTransfers(int[] balance)
        {
            if (balance.All(b => b == 0))
                return 0;
            
            if (cache.TryGetValue(balance, out var result))
                return result;

            var min = int.MaxValue;

            for (var i = 0; i < balance.Length; i++)
            {
                if (balance[i] <= 0)
                    continue;

                for (var j = 0; j < balance.Length; j++)
                {
                    if (balance[j] >= 0)
                        continue;
                    
                    var amount = Math.Min(balance[i], -balance[j]);
                    balance[i] -= amount;
                    balance[j] += amount;
                    min = Math.Min(min, MinTransfers(balance));
                    balance[i] += amount;
                    balance[j] -= amount;
                }
            }

            var key = balance.ToArray();
            return cache[key] = min + 1;
        }
    }

/*
    private readonly struct State : IEquatable<State>
    {
        private readonly int[] balance;

        private State(int[] balance) => this.balance = balance;

        public bool Equals(State other) => 

        public override int GetHashCode()
        {

        }
    }
}
*/

}