public class Solution
{
    public int LongestCommonPrefix(int[] arr1, int[] arr2)
    {
        var longest = 0;
        var trie = new Node();

        foreach (var num1 in arr1)
            trie.Add(num1);

        foreach (var num2 in arr2)
        {
            var length = trie.CommonPrefix(num2);
            longest = Math.Max(length, longest);
        }

        return longest;
    }
}

public class Node
{
    const int MaxDigits = 10;
    ArrayOf10Nodes Children;

    [System.Runtime.CompilerServices.InlineArray(10)]
    private struct ArrayOf10Nodes { Node _element; }

    public void Add(int num)
    {
        Span<byte> digits = stackalloc byte[MaxDigits];
        num.TryFormat(digits, out var count);
        var current = this;

        foreach (var digit in digits[..count])
        {
            current = current.Children[digit - '0'] ??= new();
        }
    }

    public int CommonPrefix(int num)
    {
        Span<byte> digits = stackalloc byte[MaxDigits];
        num.TryFormat(digits, out var count);
        var current = this;
        var length = 0;

        foreach (var digit in digits[..count])
        {
            current = current.Children[digit - '0'];

            if (current == null)
                break;

            length += 1;
        }

        return length;
    }
}