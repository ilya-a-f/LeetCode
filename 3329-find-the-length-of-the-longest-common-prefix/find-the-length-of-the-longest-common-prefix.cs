public class Solution
{
    public int LongestCommonPrefix(int[] arr1, int[] arr2)
    {
        var root = new Node();
        // Initialize to 0 instead of int.MinValue since lengths cannot be negative
        var result = 0; 

        foreach (var num1 in arr1)
            root.Add(num1);

        foreach (var num2 in arr2)
        {
            // Pass the current max result to allow for early pruning
            var prefix = root.CommonPrefix(num2, result);
            if (prefix > result)
            {
                result = prefix;
            }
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
            current = current.Children[digit - '0'] ??= new();
        }
    }

    public int CommonPrefix(int num, int currentMax)
    {
        Span<byte> digits = stackalloc byte[MaxDigits];
        num.TryFormat(digits, out var count);
        
        // Early Pruning: If the number's total digits can't possibly exceed 
        // the max prefix length found so far, skip the Trie traversal entirely.
        if (count <= currentMax)
            return 0;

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