public class Solution
{
    public int FindMaximumXOR(int[] nums)
    {
        var result = 0;
        var max = nums.Max();
        var trie = new TrieNode();
        var highestBit = int.Log2(max);
        trie.Insert(nums[0], highestBit);

        for (var i = 1; i < nums.Length; i++)
        {
            var maximum = MaximizeXOR(trie, nums[i]);
            result = Math.Max(result, maximum);
            trie.Insert(nums[i], highestBit);
        }

        return result;

        int MaximizeXOR(TrieNode node, int candidate)
        {
            for (var i = highestBit; i >= 0; i--)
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
    }
}

public class TrieNode
{
    public TrieNode One { get; set; }

    public TrieNode Zero { get; set; }

    public void Insert(int num, int highestBit)
    {
        var node = this;

        for (var i = highestBit; i >= 0; i--)
        {
            if ((num & 1 << i) != 0)
                node = node.One ??= new();
            else
                node = node.Zero ??= new();
        }
    }
}