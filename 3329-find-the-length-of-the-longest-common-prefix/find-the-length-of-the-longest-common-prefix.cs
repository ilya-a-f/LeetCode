public class Solution
{
    public int LongestCommonPrefix(int[] arr1, int[] arr2)
    {
        var trie = new Trie(arr1.Length);   // capacity known upfront → exact pre-allocation
        Array.ForEach(arr1, trie.Add);
        return arr2.Max(trie.CommonPrefix);
    }
}

public class Trie
{
    const int MaxDigits = 10;
    const int Branching = 10;

    readonly int[] nodes;  // flat layout: nodes[nodeId * 10 + digit] = childId, 0 = no child
    int next = 1;          // next free node id; root is fixed at 0

    public Trie(int capacity)
    {
        // One contiguous block replaces (capacity × MaxDigits) individual Node + Node[10] allocations
        nodes = new int[(capacity * MaxDigits + 1) * Branching];
    }

    public void Add(int num)
    {
        var current = 0;  // root
        Span<byte> digits = stackalloc byte[MaxDigits];
        num.TryFormat(digits, out var count);

        foreach (var digit in digits[..count])
        {
            // ref avoids recomputing the same index for both the read and conditional write
            ref var child = ref nodes[current * Branching + (digit - '0')];
            if (child == 0) child = next++;   // allocate new node inline, no heap call
            current = child;
        }
    }

    public int CommonPrefix(int num)
    {
        var length = 0;
        var current = 0;  // root
        Span<byte> digits = stackalloc byte[MaxDigits];
        num.TryFormat(digits, out var count);

        foreach (var digit in digits[..count])
        {
            var child = nodes[current * Branching + (digit - '0')];
            if (child == 0) return length;
            current = child;
            length++;
        }

        return length;
    }
}