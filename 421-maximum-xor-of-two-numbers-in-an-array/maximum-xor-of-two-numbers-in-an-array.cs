public class Solution
{
    public int FindMaximumXOR(int[] nums)
    {
        var firstBit = int.Log2(nums.Max());
        var trie = new TrieNode(firstBit);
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

public class TrieNode(int firstBit = 0)
{
    public TrieNode Zero { get; set; }

    public TrieNode One { get; set; }

    public int GetMaximum(int candidate)
    {
        var node = this;

        for (var i = firstBit; i >= 0; i--)
        {
            if ((candidate & 1 << i) == 0 && node.One != null ||
                (candidate & 1 << i) != 0 && node.Zero == null)
            {
                candidate ^= 1 << i;
                node = node.One;
            }
            else
            {
                node = node.Zero;
            }
        }

        return candidate;
    }

    public void Add(int num)
    {
        var node = this;

        for (var i = firstBit; i >= 0; i--)
        {
            if ((num & 1 << i) == 0)
                node = node.Zero ??= new();
            else
                node = node.One ??= new();
        }
    }
}