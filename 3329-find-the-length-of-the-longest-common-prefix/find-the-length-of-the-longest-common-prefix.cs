public class Solution
{
    public int LongestCommonPrefix(int[] arr1, int[] arr2)
    {
        var root = new Node();
        Array.ForEach(arr1, root.Add);
        return arr2.Max(root.CommonPrefix);
    }
}

// A fixed-size buffer of exactly 10 Node refs, laid out inline inside the Node object
[System.Runtime.CompilerServices.InlineArray(10)]
public struct NodeChildren
{
    private Node _element;  // single marker field — defines the element type for the buffer
}

public class Node
{
    const int MaxDigits = 10;
    NodeChildren Children;  // inline struct: 10 refs live inside Node, no separate Node[10] allocation

    public void Add(int num)
    {
        var current = this;
        Span<byte> digits = stackalloc byte[MaxDigits];
        num.TryFormat(digits, out var count);

        foreach (var digit in digits[..count])
        {
            current.Children[digit - '0'] ??= new();   // compiler resolves to ref-returning indexer
            current = current.Children[digit - '0'];
        }
    }

    public int CommonPrefix(int num)
    {
        var length = 0;
        var current = this;
        Span<byte> digits = stackalloc byte[MaxDigits];
        num.TryFormat(digits, out var count);

        foreach (var digit in digits[..count])
        {
            if (current.Children[digit - '0'] == null)
                return length;

            current = current.Children[digit - '0'];
            length += 1;
        }

        return length;
    }
}