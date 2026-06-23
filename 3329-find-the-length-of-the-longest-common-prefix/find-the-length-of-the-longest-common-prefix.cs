public class Solution
{
    public int LongestCommonPrefix(int[] arr1, int[] arr2)
    {
        var root = new Node();
        Array.ForEach(arr1, root.Add);
        return arr2.Max(root.CommonPrefix);
    }
}

public class Node
{
    const int MaxDigits = 10;
    Dictionary<char, Node> Children = new();

    public void Add(int num)
    {
        var current = this;
        Span<char> digits = stackalloc char[MaxDigits];
        num.TryFormat(digits, out var count);

        foreach (var digit in digits[..count])
        {
            current.Children.TryAdd(digit, new());
            current = current.Children[digit];
        }
    }

    public int CommonPrefix(int num)
    {
        var length = 0;
        var current = this;
        Span<char> digits = stackalloc char[MaxDigits];
        num.TryFormat(digits, out var count);

        foreach (var digit in digits[..count])
        {
            if (!current.Children.TryGetValue(digit, out current))
                return length;

            length += 1;
        }

        return length;
    }
}