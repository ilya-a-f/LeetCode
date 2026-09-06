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
            if ((num & 1 << i) == 0)
            {
                num ^= node.One != null ? 1 << i : 0;
                node = node.One ?? node.Zero;
            }
            else
            {
                num ^= node.Zero == null ? 1 << i : 0;
                node = node.Zero ?? node.One;
            }
        }

        return num;
    }

    public void Add(int num)
    {
        var node = this;

        for (var i = FirstBit; i >= 0; i--)
        {
            if ((num & 1 << i) == 0)
                node = node.Zero ??= new();
            else
                node = node.One ??= new();
        }
    }
}