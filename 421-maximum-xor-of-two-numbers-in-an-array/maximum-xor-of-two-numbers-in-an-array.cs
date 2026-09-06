public class Solution
{
    public int FindMaximumXOR(int[] nums)
    {
        var trie = new TrieNode();
        trie.Add(nums[0]);
        var result = 0;

        for (var i = 1; i < nums.Length; i++)
        {
            var maximum = trie.GetMaximum(nums[i]);
            result = Math.Max(result, maximum);
            trie.Add(nums[i]);
        }

        return result;
    }
}

public class TrieNode
{
    const int FirstBit = sizeof(int) * 8 - 1;

    public TrieNode Zero { get; set; }

    public TrieNode One { get; set; }

    public int GetMaximum(int num)
    {
        var node = this;

        for (var i = FirstBit; i >= 0; i--)
        {
            var digit = num >> i & 1;

            if (digit == 0)
            {
                if (node.One != null)
                {
                    num ^= 1 << i;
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
                    num ^= 1 << i;
                    node = node.One;
                }
            }
        }

        return num;
    }

    public void Add(int num)
    {
        var node = this;

        for (var i = FirstBit; i >= 0; i--)
        {
            var digit = num >> i & 1;

            if (digit == 0)
                node = node.Zero ??= new();

            if (digit == 1)
                node = node.One ??= new();
        }
    }
}