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
    Node[] Children = new Node[10];

    public void Add(int num)
    {
        var current = this;
        Span<byte> buffer = stackalloc byte[10];
        num.TryFormat(buffer, out var count);

        for (var i = 0; i < count; i++)
        {
            var digit = buffer[i];
            current.Children[digit - '0'] ??= new();
            current = current.Children[digit - '0'];
        }
    }

    public int CommonPrefix(int num)
    {
        var length = 0;
        var current = this;
        Span<byte> buffer = stackalloc byte[10];
        num.TryFormat(buffer, out var count);

        for (var i = 0; i < count; i++)
        {
            var digit = buffer[i];

            if (current.Children[digit - '0'] == null)
                return length;

            current = current.Children[digit - '0'];
            length += 1;
        }

        return length;
    }
}