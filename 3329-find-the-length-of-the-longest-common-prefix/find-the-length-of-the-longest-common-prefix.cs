public class Solution
{
    public int LongestCommonPrefix(int[] arr1, int[] arr2)
    {
        var root = new Node();
        var result = int.MinValue;

        foreach (var num1 in arr1)
            root.Add(num1);

        foreach (var num2 in arr2)
        {
            var prefix = root.CommonPrefix(num2);
            result = Math.Max(result, prefix);
        }

        return result;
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
            ref var child = ref current.Children[digit - '0'];
            current = child ??= new Node();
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
                return length;

            length += 1;
        }

        return length;
    }
}