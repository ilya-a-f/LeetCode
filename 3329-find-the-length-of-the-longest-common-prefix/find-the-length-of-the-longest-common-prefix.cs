public class Solution
{
    public int LongestCommonPrefix(int[] arr1, int[] arr2)
    {
        var result = 0;
        var root = new Node();
        Array.ForEach(arr1, root.Add);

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
    public Node[] Children { get; } = new Node[10];

    public bool IsEnd { get; private set; }

    public void Add(int num)
    {
        var current = this;

        for (var d = (int)Math.Log10(num); d >= 0; d--)
        {
            var digit = num / (int)Math.Pow(10, d) % 10;
            current.Children[digit] ??= new();
            current = current.Children[digit];
        }

        current.IsEnd = true;
    }

    public int CommonPrefix(int num)
    {
        var length = 0;
        var current = this;

        for (var d = (int)Math.Log10(num); d >= 0; d--)
        {
            var digit = num / (int)Math.Pow(10, d) % 10;
            if (current.Children[digit] == null)
                return length;

            current = current.Children[digit];
            length += 1;
        }

        return length;
    }
}