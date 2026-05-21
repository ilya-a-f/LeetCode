public class Solution
{
    public int LongestCommonPrefix(int[] arr1, int[] arr2)
    {
        var result = 0;
        var root = new Node();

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
    public bool IsEnd { get; private set; }

    public Node[] Children { get; } = new Node[10];

    public void Add(int num)
    {
        var current = this;
        var digits = (int)Math.Log10(num) + 1;

        for (var i = digits; i > 0; i--)
        {
            var digit = num / (int)Math.Pow(10, i - 1) % 10;
            current.Children[digit] ??= new Node();
            current = current.Children[digit];
        }

        current.IsEnd = true;
    }

    public int CommonPrefix(int num, int length = 0)
    {
        var lenght = 0;
        var current = this;
        var digits = (int)Math.Log10(num) + 1;

        for (var i = digits; i > 0; i--)
        {
            var digit = num / (int)Math.Pow(10, i - 1) % 10;
            if (current.Children[digit] == null)
                return length;

            current = current.Children[digit];
            length += 1;
        }

        return length;
    }
}