public class Solution
{
    public class TrieNode
    {
        public readonly Dictionary<int, TrieNode> Children = [];
    }

    public int CountDistinct(int[] nums, int k, int p)
    {
        var result = 0;
        var trie = new TrieNode();

        for (var i = 0; i < nums.Length; i++)
        {
            var node = trie;
            var divisible = 0;

            for (var j = i; j < nums.Length; j++)
            {
                divisible += (nums[j] % p == 0) ? 1 : 0;

                if (!node.Children.TryGetValue(nums[j], out var next))
                {
                    node.Children[nums[j]] = next = new();
                    result += (divisible <= k) ? 1 : 0;
                }

                node = next;
            }
        }

        return result;
    }
}