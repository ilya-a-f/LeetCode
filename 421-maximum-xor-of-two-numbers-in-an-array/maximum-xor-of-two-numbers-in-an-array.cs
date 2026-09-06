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

        for (var i = sizeof(int) * 8 - 1; i >= 0; i--)
        {
            var mask = 1 << i;
            var digit = num >> i & 1;

            if (digit == 0)
            {
                if (node.One != null)
                {
                    num ^= mask;
                    node = node.One;
                }
                else
                {
                    node = node.Zero;
                }
            }

            if (digit == 1)
            {
                if (node.Zero != null)
                {
                    node = node.Zero;
                }
                else
                {
                    num ^= mask;
                    node = node.One;
                }
            }
        }

        return num;
    }

    public void Add(int num)
    {
        var node = this;

        for (var i = sizeof(int) * 8 - 1; i >= 0; i--)
        {
            var digit = num >> i & 1;

            if (digit == 0)
                node = node.Zero ??= new();

            if (digit == 1)
                node = node.One ??= new();
        }
    }
}