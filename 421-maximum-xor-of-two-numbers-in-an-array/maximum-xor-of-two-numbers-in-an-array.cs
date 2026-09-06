public class Solution
{
    public int FindMaximumXOR(int[] nums)
    {
        var result = 0;
        var trie = new Node();
        trie.Add(nums[0]);

        for (var i = 1; i < nums.Length; i++)
        {
            var maximum = trie.GetMaximum(nums[i]);
            result = Math.Max(result, maximum);
            trie.Add(nums[i]);
        }

        return result;
    }
}

public class Node
{
    public Node Zero { get; set; }

    public Node One { get; set; }

    public int GetMaximum(int num)
    {
        var node = this;
        var maximum = new char[32];
        var str = Convert.ToString(num, 2);
        Array.Fill(maximum, '0');
        var target = maximum.AsSpan(maximum.Length - str.Length);
        str.CopyTo(target);

        foreach (ref var digit in maximum.AsSpan())
        {
            if (digit == '0' && node.One != null)
            {
                node = node.One;
                digit = '1';
            }
            else if (digit == '1' && node.Zero != null)
            {
                node = node.Zero;
                continue;
            }
            else
            {
                digit = '0';
                node = node.Zero ?? node.One;
            }
        }

        var result = new string(maximum);
        return Convert.ToInt32(result, 2);
    }

    public void Add(int num)
    {
        var node = this;
        var str = Convert.ToString(num, 2).PadLeft(32, '0');

        foreach (var digit in str)
        {
            if (digit == '0')
                node = node.Zero ??= new();
            else
                node = node.One ??= new();
        }
    }
}