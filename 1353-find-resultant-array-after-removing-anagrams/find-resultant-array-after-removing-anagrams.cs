public class Solution
{
    public IList<string> RemoveAnagrams(string[] words)
    {
        var stack = new Stack<(string key, string word)>();

        foreach (var word in words)
        {
            var key = string.Concat(word.Order());

            if (!stack.TryPeek(out var t) || t.key != key)
                stack.Push((key, word));
        }

        return stack.Select(p => p.word).Reverse().ToList();
    }
}