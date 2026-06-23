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

        foreach (var digit in GetDigits(buffer, num))
        {
            current.Children[digit] ??= new();
            current = current.Children[digit];
        }
    }

    public int CommonPrefix(int num)
    {
        var length = 0;
        var current = this;
        Span<byte> buffer = stackalloc byte[10];

        foreach (var digit in GetDigits(buffer, num))
        {
            if (current.Children[digit] == null)
                return length;

            current = current.Children[digit];
            length += 1;
        }

        return length;
    }

    public Span<byte> GetDigits(Span<byte> buffer, int num)
    {
        var index = 0;

        for (; num > 0; num /= 10)
            buffer[index++] = (byte)(num % 10);

        buffer = buffer[..index];
        buffer.Reverse();
        return buffer;
    }
}