public class Solution
{
    public int LongestCommonPrefix(int[] arr1, int[] arr2)
    {
        var root = new Node();
        foreach (var num1 in arr1)
            root.Add(num1);
        //Array.ForEach(arr1, root.Add);
        var result = 0;
        foreach (var num2 in arr2)
            result = Math.Max(result, root.CommonPrefix(num2));
        return result;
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

        foreach (var digit in buffer[..count])
        {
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

        foreach (var digit in buffer[..count])
        {
            if (current.Children[digit - '0'] == null)
                return length;

            current = current.Children[digit - '0'];
            length += 1;
        }

        return length;
    }
}