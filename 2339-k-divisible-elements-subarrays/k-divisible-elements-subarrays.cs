public class Solution
{
    public int CountDistinct(int[] nums, int k, int p)
    {
        var result = 0;
        var trie = new TrieNode();
        Console.WriteLine(nums.Length);

        for (var i = 0; i < nums.Length; i++)
        {
            var count = 0;
            var node = trie;

            for (var j = i; j < nums.Length; j++)
            {
                if (nums[j] % p == 0)
                    count++;

                if (!node.Children.TryGetValue(nums[j], out var next))
                {
                    node.Children[nums[j]] = next = new();

                    if (count <= k)
                        result++;
                    else
                        break;
                }

                node = next;
            }
        }

        return result;
    }
}

public class TrieNode
{
    public readonly Dictionary<int, TrieNode> Children = [];
}