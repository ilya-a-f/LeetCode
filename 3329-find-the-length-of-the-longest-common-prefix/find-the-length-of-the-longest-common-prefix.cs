public class Solution
{
    public int LongestCommonPrefix(int[] arr1, int[] arr2)
    {
        var root = new Node();
        foreach (var num in arr1)
            root.Add(num);

        var max = int.MinValue;
        foreach (var num in arr2)
            max = Math.Max(max, root.CommonPrefix(num));

        return max;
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
        var current = this;
        Span<byte> digits = stackalloc byte[MaxDigits];
        num.TryFormat(digits, out var count);

        foreach (var digit in digits[..count])
        {
            current.Children[digit - '0'] ??= new();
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